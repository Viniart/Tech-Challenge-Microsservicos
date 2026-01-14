namespace Core.Common.Interface;

public interface IWebhookQueue
{
    void Enqueue(string payload);
    Task<string> DequeueAsync(CancellationToken cancellationToken);
}
