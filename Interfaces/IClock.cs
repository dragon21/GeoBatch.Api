namespace GeoBatch.Api.Interfaces;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}