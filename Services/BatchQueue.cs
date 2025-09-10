using GeoBatch.Api.Interfaces;
using System.Collections.Concurrent;

namespace GeoBatch.Api.Services;

public class BatchQueue : IBatchQueue
{
    private readonly ConcurrentQueue<Guid> _queue = new();

    public void Enqueue(Guid batchId) => _queue.Enqueue(batchId);

    public bool TryDequeue(out Guid batchId) => _queue.TryDequeue(out batchId);
}
