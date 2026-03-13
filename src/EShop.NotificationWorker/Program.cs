using EShop.NotificationWorker.Workers;
using EShop.Contracts.Messaging;

var builder = Host.CreateApplicationBuilder(args);

if (builder.Configuration.GetValue<bool>("ServiceBus:UseInMemory"))
{
    builder.Services.AddSingleton<IMessageBus, InMemoryMessageBus>();
}
else
{
    var connectionString = builder.Configuration["ServiceBus:ConnectionString"] ?? "";
    builder.Services.AddSingleton<IMessageBus>(new ServiceBusMessageBus(connectionString));
}

builder.Services.AddHostedService<NotificationHandler>();

var host = builder.Build();
host.Run();
