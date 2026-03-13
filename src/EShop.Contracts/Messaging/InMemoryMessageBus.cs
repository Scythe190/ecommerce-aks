using System.Collections.Concurrent;
using System.Text.Json;

namespace EShop.Contracts.Messaging;

public class InMemoryMessageBus : IMessageBus
{
    private readonly ConcurrentDictionary<string, List<Func<string, Task>>> _handlers = new();

    public async Task PublishAsync<T>(string topicName, T message) where T : class
    {
        var json = JsonSerializer.Serialize(message);
        if (_handlers.TryGetValue(topicName, out var handlers))
        {
            foreach (var handler in handlers.ToList())
            {
                await handler(json);
            }
        }
    }

    public Task SubscribeAsync<T>(string topicName, string subscriptionName, Func<T, Task> handler, CancellationToken cancellationToken = default) where T : class
    {
        var handlers = _handlers.GetOrAdd(topicName, _ => new List<Func<string, Task>>());
        handlers.Add(async json =>
        {
            var message = JsonSerializer.Deserialize<T>(json);
            if (message is not null)
                await handler(message);
        });
        return Task.CompletedTask;
    }
}
