using GeoBatch.Api.Interfaces;

namespace GeoBatch.Api.Services;

public class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}