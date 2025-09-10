namespace GeoBatch.Api.Models;

public class BatchStatusResponse
{
    public Guid BatchId { get; init; }
    public string Status { get; init; }
    public int Completed { get; init; }
    public int Total { get; init; }
    public int Failed { get; init; }
    public string Progress { get; init; }          // "20/100"
    public DateTimeOffset? EtaUtc { get; init; }   // estimated finish time (UTC)
    public double? SecondsRemaining { get; init; }

    public BatchStatusResponse(
        Guid batchId,
        string status,
        int completed,
        int total,
        int failed,
        string progress,
        DateTimeOffset? etaUtc,
        double? secondsRemaining)
    {
        BatchId = batchId;
        Status = status;
        Completed = completed;
        Total = total;
        Failed = failed;
        Progress = progress;
        EtaUtc = etaUtc;
        SecondsRemaining = secondsRemaining;
    }
}

