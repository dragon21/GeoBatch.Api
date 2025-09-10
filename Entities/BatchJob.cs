using System.ComponentModel.DataAnnotations;

namespace GeoBatch.Api.Entities;

public class BatchJob
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public BatchStatus Status { get; set; } = BatchStatus.Pending;
    public int TotalCount { get; set; }
    public int CompletedCount { get; set; }
    public int FailedCount { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? StartedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }

    // For simple ETA calculation
    public long TotalProcessingMs { get; set; }

    public List<BatchItem> Items { get; set; } = new();
}

public class BatchItem
{
    [Key]
    public long Id { get; set; }

    public Guid BatchJobId { get; set; }
    public BatchJob BatchJob { get; set; } = default!;

    [MaxLength(64)]
    public string Ip { get; set; } = default!;

    public ItemStatus Status { get; set; } = ItemStatus.Pending;

    public long? GeoLookupId { get; set; }
    public GeoLookup? GeoLookup { get; set; }

    [MaxLength(512)]
    public string? Error { get; set; }

    public DateTimeOffset? StartedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
}
