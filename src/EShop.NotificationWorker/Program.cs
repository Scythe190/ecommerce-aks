using Azure.Messaging.ServiceBus;
using EShop.NotificationWorker.Workers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(sp =>
{
    var connectionString = builder.Configuration["ServiceBus:ConnectionString"] ?? "";
    return new ServiceBusClient(connectionString);
});

builder.Services.AddHostedService<NotificationHandler>();

var host = builder.Build();
host.Run();
