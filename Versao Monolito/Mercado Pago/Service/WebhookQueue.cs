using Core.Common.Interface;

using System.Threading.Channels;

namespace Core.Common.Service;

public class WebhookQueue : IWebhookQueue
{
    private readonly Channel<string> _queue = Channel.CreateUnbounded<string>();

    public void Enqueue(string payload)
    {
        if (!_queue.Writer.TryWrite(payload))
            throw new InvalidOperationException("Não foi possível enfileirar o payload.");
    }

    public async Task<string> DequeueAsync(CancellationToken cancellationToken)
    {
        return await _queue.Reader.ReadAsync(cancellationToken);
    }
}
