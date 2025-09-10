namespace GeoBatch.Api.Models;

public class BatchCreateResponse
{
    public Guid BatchId { get; init; }
    public string StatusUrl { get; init; }

    public BatchCreateResponse(Guid batchId, string statusUrl)
    {
        BatchId = batchId;
        StatusUrl = statusUrl;
    }
}
