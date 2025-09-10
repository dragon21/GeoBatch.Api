using GeoBatch.Api.Data;
using GeoBatch.Api.Entities;
using GeoBatch.Api.Interfaces;
using GeoBatch.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace GeoBatch.Api.Services;

public class GeoService : IGeoService
{
    private readonly AppDbContext _db;
    private readonly IFreeGeoIpClient _client;
    private readonly ILogger<GeoService> _logger;
    private readonly IConfiguration _config;
    private readonly IClock _clock;

    public GeoService(AppDbContext db, IFreeGeoIpClient client, ILogger<GeoService> logger, IConfiguration config, IClock clock)
    {
        _db = db;
        _client = client;
        _logger = logger;
        _config = config;
        _clock = clock;
    }

    public async Task<GeoResponse?> GetSingleIPAsync(string ip, CancellationToken ct = default)
    {
        if (!IPAddress.TryParse(ip, out _)) return null;

        var resp = await _client.GetIPDataAsync(ip, ct);
        if (resp is null) return null;

        var entity = new GeoLookup
        {
            Ip = resp.Ip,
            CountryCode = resp.CountryCode,
            CountryName = resp.CountryName,
            TimeZone = resp.TimeZone,
            Latitude = resp.Latitude,
            Longitude = resp.Longitude,
            CreatedAtUtc = _clock.UtcNow
        };

        _db.GeoLookups.Add(entity);
        await _db.SaveChangesAsync(ct);

        return resp;
    }

    public async Task<Guid> CreateBatchAsync(IEnumerable<string> ips, CancellationToken ct = default)
    {
        var list = ips.Where(ip => IPAddress.TryParse(ip, out _)).Distinct().ToList();

        var job = new BatchJob
        {
            Status = BatchStatus.Pending,
            TotalCount = list.Count,
            CreatedAtUtc = _clock.UtcNow
        };

        foreach (var ip in list)
        {
            job.Items.Add(new BatchItem { Ip = ip, Status = ItemStatus.Pending });
        }

        _db.BatchJobs.Add(job);
        await _db.SaveChangesAsync(ct);

        return job.Id;
    }

    public async Task ProcessBatchAsync(Guid batchId, CancellationToken ct)
    {
        var job = await _db.BatchJobs.Include(j => j.Items).FirstOrDefaultAsync(j => j.Id == batchId, ct);
        if (job is null) return;

        job.Status = BatchStatus.Running;
        job.StartedAtUtc = _clock.UtcNow;
        await _db.SaveChangesAsync(ct);

        var dop = Math.Max(1, _config.GetValue<int?>("BatchProcessing:DegreeOfParallelism") ?? 5);
        var swTotal = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            await Parallel.ForEachAsync(job.Items.Where(i => i.Status == ItemStatus.Pending), new ParallelOptions
            {
                CancellationToken = ct,
                MaxDegreeOfParallelism = dop
            }, async (item, token) =>
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                try
                {
                    item.Status = ItemStatus.Running;
                    item.StartedAtUtc = _clock.UtcNow;
                    await _db.SaveChangesAsync(token);

                    var resp = await _client.GetIPDataAsync(item.Ip, token);
                    if (resp is null)
                    {
                        item.Status = ItemStatus.Failed;
                        item.Error = "Lookup failed.";
                    }
                    else
                    {
                        var entity = new GeoLookup
                        {
                            Ip = resp.Ip,
                            CountryCode = resp.CountryCode,
                            CountryName = resp.CountryName,
                            TimeZone = resp.TimeZone,
                            Latitude = resp.Latitude,
                            Longitude = resp.Longitude,
                            CreatedAtUtc = _clock.UtcNow
                        };
                        _db.GeoLookups.Add(entity);
                        await _db.SaveChangesAsync(token);

                        item.Status = ItemStatus.Succeeded;
                        item.GeoLookupId = entity.Id;
                    }
                }
                catch (Exception ex)
                {
                    item.Status = ItemStatus.Failed;
                    item.Error = ex.Message;
                }
                finally
                {
                    item.CompletedAtUtc = _clock.UtcNow;
                    sw.Stop();

                    if (item.Status == ItemStatus.Succeeded) job.CompletedCount++;
                    if (item.Status == ItemStatus.Failed) job.FailedCount++;

                    job.TotalProcessingMs += sw.ElapsedMilliseconds;
                    await _db.SaveChangesAsync(token);
                }
            });

            job.Status = BatchStatus.Completed;
            job.CompletedAtUtc = _clock.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
        catch (OperationCanceledException)
        {
            job.Status = BatchStatus.Canceled;
            await _db.SaveChangesAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Batch {BatchId} failed.", batchId);
            job.Status = BatchStatus.Failed;
            await _db.SaveChangesAsync(ct);
        }
        finally
        {
            swTotal.Stop();
        }
    }

    public async Task<BatchJob?> GetBatchAsync(Guid batchId, CancellationToken ct = default)
    {
        return await _db.BatchJobs.Include(j => j.Items).FirstOrDefaultAsync(j => j.Id == batchId, ct);
    }

    public (DateTimeOffset? etaUtc, double? secondsRemaining) EstimateEta(BatchJob job)
    {
        var done = job.CompletedCount + job.FailedCount;
        var total = Math.Max(1, job.TotalCount);
        if (done == 0) return (null, null);

        var avgMs = (double)job.TotalProcessingMs / done;
        var remaining = total - done;
        var remainingMs = remaining * avgMs;
        var eta = _clock.UtcNow.AddMilliseconds(remainingMs);
        return (eta, remainingMs / 1000.0);
    }
}
