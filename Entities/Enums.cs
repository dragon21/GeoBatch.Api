namespace GeoBatch.Api.Entities;

public enum BatchStatus
{
    Pending = 0,
    Running = 1,
    Completed = 2,
    Failed = 3,
    Canceled = 4
}

public enum ItemStatus
{
    Pending = 0,
    Running = 1,
    Succeeded = 2,
    Failed = 3
}

