targetScope = 'resourceGroup'

@description('Short workload name used in resource names.')
param workload string = 'oi'

@description('Environment name used in resource names.')
param environment string = 'dev'

param location string = resourceGroup().location

@description('Create the Event Grid subscriptions. Deploy the function code first, then set to true.')
param deployEventSubscriptions bool = false

@description('Callback URL for the sample partner acme-installers.')
param acmeCallbackUrl string = 'https://partner.example/callbacks/orders'

var namePrefix = '${workload}-${environment}'
var suffix = uniqueString(resourceGroup().id)
var storagePrefix = 'st${workload}${environment}'
var dataStorageName = take('${storagePrefix}d${suffix}', 24)
var hostStorageName = take('${storagePrefix}h${suffix}', 24)
var deploymentContainer = 'deploymentpackage'
var deadLetterContainer = 'eventgrid-deadletter'
var functionAppName = 'func-${namePrefix}-${suffix}'
var orderEventsTopicName = 'evgt-${namePrefix}-order-events-${suffix}'

resource logs 'Microsoft.OperationalInsights/workspaces@2023-09-01' = {
  name: 'log-${namePrefix}'
  location: location
  properties: {
    sku: {
      name: 'PerGB2018'
    }
    retentionInDays: 30
  }
}

resource insights 'Microsoft.Insights/components@2020-02-02' = {
  name: 'appi-${namePrefix}'
  location: location
  kind: 'web'
  properties: {
    Application_Type: 'web'
    WorkspaceResourceId: logs.id
  }
}

resource dataStorage 'Microsoft.Storage/storageAccounts@2024-01-01' = {
  name: dataStorageName
  location: location
  kind: 'StorageV2'
  sku: {
    name: 'Standard_LRS'
  }
  properties: {
    allowBlobPublicAccess: false
    allowSharedKeyAccess: false
    minimumTlsVersion: 'TLS1_2'
  }
}

resource dataBlobs 'Microsoft.Storage/storageAccounts/blobServices@2024-01-01' = {
  parent: dataStorage
  name: 'default'
}

resource batchesContainer 'Microsoft.Storage/storageAccounts/blobServices/containers@2024-01-01' = {
  parent: dataBlobs
  name: 'partner-batches'
}

resource hostStorage 'Microsoft.Storage/storageAccounts@2024-01-01' = {
  name: hostStorageName
  location: location
  kind: 'StorageV2'
  sku: {
    name: 'Standard_LRS'
  }
  properties: {
    allowBlobPublicAccess: false
    allowSharedKeyAccess: false
    minimumTlsVersion: 'TLS1_2'
  }
}

resource hostBlobs 'Microsoft.Storage/storageAccounts/blobServices@2024-01-01' = {
  parent: hostStorage
  name: 'default'
}

resource packageContainer 'Microsoft.Storage/storageAccounts/blobServices/containers@2024-01-01' = {
  parent: hostBlobs
  name: deploymentContainer
}

resource deadLetters 'Microsoft.Storage/storageAccounts/blobServices/containers@2024-01-01' = {
  parent: hostBlobs
  name: deadLetterContainer
}

module messaging 'modules/messaging.bicep' = {
  name: 'messaging'
  params: {
    location: location
    namePrefix: namePrefix
    uniqueSuffix: suffix
    orderEventsTopicName: orderEventsTopicName
    logAnalyticsWorkspaceId: logs.id
  }
}

resource plan 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: 'plan-${namePrefix}'
  location: location
  kind: 'functionapp'
  sku: {
    name: 'FC1'
    tier: 'FlexConsumption'
  }
  properties: {
    reserved: true
  }
}

resource functionApp 'Microsoft.Web/sites@2024-04-01' = {
  name: functionAppName
  location: location
  kind: 'functionapp,linux'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    functionAppConfig: {
      deployment: {
        storage: {
          type: 'blobContainer'
          value: '${hostStorage.properties.primaryEndpoints.blob}${deploymentContainer}'
          authentication: {
            type: 'SystemAssignedIdentity'
          }
        }
      }
      scaleAndConcurrency: {
        maximumInstanceCount: 40
        instanceMemoryMB: 2048
      }
      runtime: {
        name: 'dotnet-isolated'
        version: '10.0'
      }
    }
    siteConfig: {
      appSettings: [
        { name: 'AzureWebJobsStorage__accountName', value: hostStorage.name }
        { name: 'APPLICATIONINSIGHTS_CONNECTION_STRING', value: insights.properties.ConnectionString }
        { name: 'ServiceBus__fullyQualifiedNamespace', value: messaging.outputs.serviceBusFqdn }
        { name: 'EventGrid__TopicEndpoint', value: messaging.outputs.orderEventsEndpoint }
        { name: 'PartnerCallbacks__acme-installers', value: acmeCallbackUrl }
      ]
    }
  }
}

module roles 'modules/roles.bicep' = {
  name: 'roles'
  params: {
    functionPrincipalId: functionApp.identity.principalId
    serviceBusNamespaceName: messaging.outputs.serviceBusNamespaceName
    orderEventsTopicName: orderEventsTopicName
    dataStorageName: dataStorage.name
    hostStorageName: hostStorage.name
    deadLetterPrincipalIds: [
      messaging.outputs.orderEventsPrincipalId
      batchTopic.identity.principalId
    ]
  }
}

resource batchTopic 'Microsoft.EventGrid/systemTopics@2025-02-15' = {
  name: 'evgst-${namePrefix}-batches'
  location: location
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    source: dataStorage.id
    topicType: 'Microsoft.Storage.StorageAccounts'
  }
}

resource batchTopicDiagnostics 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  scope: batchTopic
  name: 'to-log-analytics'
  properties: {
    workspaceId: logs.id
    logs: [{ categoryGroup: 'allLogs', enabled: true }]
    metrics: [{ category: 'AllMetrics', enabled: true }]
  }
}

var deadLetterDestination = {
  endpointType: 'StorageBlob'
  properties: {
    resourceId: hostStorage.id
    blobContainerName: deadLetterContainer
  }
}

resource batchSubscription 'Microsoft.EventGrid/systemTopics/eventSubscriptions@2025-02-15' = if (deployEventSubscriptions) {
  parent: batchTopic
  name: 'process-batch-file'
  dependsOn: [roles]
  properties: {
    eventDeliverySchema: 'EventGridSchema'
    destination: {
      endpointType: 'AzureFunction'
      properties: {
        resourceId: '${functionApp.id}/functions/ProcessBatchFile'
      }
    }
    filter: {
      includedEventTypes: ['Microsoft.Storage.BlobCreated']
      subjectBeginsWith: '/blobServices/default/containers/partner-batches/'
      subjectEndsWith: '.csv'
    }
    deadLetterWithResourceIdentity: {
      identity: {
        type: 'SystemAssigned'
      }
      deadLetterDestination: deadLetterDestination
    }
  }
}

resource orderEventsTopic 'Microsoft.EventGrid/topics@2025-02-15' existing = {
  name: orderEventsTopicName
}

resource notifySubscription 'Microsoft.EventGrid/topics/eventSubscriptions@2025-02-15' = if (deployEventSubscriptions) {
  parent: orderEventsTopic
  name: 'notify-partner'
  dependsOn: [roles]
  properties: {
    eventDeliverySchema: 'CloudEventSchemaV1_0'
    destination: {
      endpointType: 'AzureFunction'
      properties: {
        resourceId: '${functionApp.id}/functions/NotifyPartner'
      }
    }
    filter: {
      includedEventTypes: [
        'Contoso.OrderIntake.OrderAccepted'
        'Contoso.OrderIntake.OrderRejected'
      ]
    }
    deadLetterWithResourceIdentity: {
      identity: {
        type: 'SystemAssigned'
      }
      deadLetterDestination: deadLetterDestination
    }
  }
}

output functionAppName string = functionApp.name
output dataStorageName string = dataStorage.name
output serviceBusNamespace string = messaging.outputs.serviceBusFqdn
