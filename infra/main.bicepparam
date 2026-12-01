using 'main.bicep'

param workload = 'oi'
param environment = 'dev'
param location = 'westeurope'
param deployEventSubscriptions = false
param acmeCallbackUrl = 'https://partner.example/callbacks/orders'
