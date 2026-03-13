namespace EShop.Contracts.Messaging;

public interface IMessageBus
{
    Task PublishAsync<T>(string topicName, T message) where T : class;
    Task SubscribeAsync<T>(string topicName, string subscriptionName, Func<T, Task> handler, CancellationToken cancellationToken = default) where T : class;
}
