namespace GeoBatch.Api.Interfaces
{
    public interface IBatchQueue
    {
        void Enqueue(Guid batchId);
        bool TryDequeue(out Guid batchId);
    }
}
