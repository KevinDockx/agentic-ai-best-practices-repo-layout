using Azure.Identity;
using Azure.Messaging.EventGrid;
using Azure.Messaging.ServiceBus;
using Contoso.OrderIntake.Core;
using Contoso.OrderIntake.Functions;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);
builder.ConfigureFunctionsWebApplication();
builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

var credential = new DefaultAzureCredential();
var config = builder.Configuration;

builder.Services.AddSingleton(credential);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton(new ServiceBusClient(
    config["ServiceBus:fullyQualifiedNamespace"],
    credential));
builder.Services.AddSingleton(new EventGridPublisherClient(
    new Uri(config["EventGrid:TopicEndpoint"]!),
    credential));

builder.Services.AddSingleton<IOrderQueue, ServiceBusOrderQueue>();
builder.Services.AddSingleton<IOrderEvents, EventGridOrderEvents>();
builder.Services.AddSingleton<IBatchStore, BlobBatchStore>();
builder.Services.AddSingleton<IErpClient, FakeErpClient>();
builder.Services.AddSingleton<OrderForwarder>();
builder.Services.AddSingleton<BatchProcessor>();
builder.Services.AddHttpClient<PartnerNotifier>();

builder.Build().Run();
