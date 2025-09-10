using GeoBatch.Api.Entities;
using GeoBatch.Api.Models;

namespace GeoBatch.Api.Interfaces
{
    public interface IGeoService
    {
        Task<GeoResponse?> GetSingleIPAsync(string ip, CancellationToken ct = default);
        Task<Guid> CreateBatchAsync(IEnumerable<string> ips, CancellationToken ct = default);
        Task ProcessBatchAsync(Guid batchId, CancellationToken ct);
        Task<BatchJob?> GetBatchAsync(Guid batchId, CancellationToken ct = default);
        (DateTimeOffset? etaUtc, double? secondsRemaining) EstimateEta(BatchJob job);
    }
}
