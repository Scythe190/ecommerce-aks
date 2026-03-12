using Azure.Messaging.ServiceBus;
using System.Text.Json;

namespace EShop.OrderApi.Services;

public class ServiceBusPublisher : IAsyncDisposable
{
    private readonly ServiceBusClient _client;
    private readonly Dictionary<string, ServiceBusSender> _senders = new();

    public ServiceBusPublisher(IConfiguration config)
    {
        var connectionString = config["ServiceBus:ConnectionString"] ?? "";
        _client = new ServiceBusClient(connectionString);
    }

    public async Task PublishAsync<T>(string topicName, T message) where T : class
    {
        if (!_senders.TryGetValue(topicName, out var sender))
        {
            sender = _client.CreateSender(topicName);
            _senders[topicName] = sender;
        }

        var json = JsonSerializer.Serialize(message);
        var sbMessage = new ServiceBusMessage(json)
        {
            ContentType = "application/json",
            Subject = typeof(T).Name
        };

        await sender.SendMessageAsync(sbMessage);
    }

    public async ValueTask DisposeAsync()
    {
        foreach (var sender in _senders.Values)
            await sender.DisposeAsync();
        await _client.DisposeAsync();
    }
}
