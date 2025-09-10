CREATE DATABASE [GeoBatchDb];
GO

USE [GeoBatchDb];
GO

-- GeoLookups table
CREATE TABLE [dbo].[GeoLookups] (
    [Id] BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Ip] NVARCHAR(64) NOT NULL,
    [CountryCode] NVARCHAR(4) NULL,
    [CountryName] NVARCHAR(128) NULL,
    [TimeZone] NVARCHAR(128) NULL,
    [Latitude] FLOAT NULL,
    [Longitude] FLOAT NULL,
    [CreatedAtUtc] DATETIMEOFFSET NOT NULL DEFAULT (SYSDATETIMEOFFSET())
);
GO

CREATE INDEX IX_GeoLookups_Ip ON [dbo].[GeoLookups] ([Ip]);
GO

-- BatchJobs table
CREATE TABLE [dbo].[BatchJobs] (
    [Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
    [Status] INT NOT NULL DEFAULT (0),            -- Pending=0, Running=1, Completed=2, Failed=3, Canceled=4
    [TotalCount] INT NOT NULL DEFAULT (0),
    [CompletedCount] INT NOT NULL DEFAULT (0),
    [FailedCount] INT NOT NULL DEFAULT (0),
    [CreatedAtUtc] DATETIMEOFFSET NOT NULL DEFAULT (SYSDATETIMEOFFSET()),
    [StartedAtUtc] DATETIMEOFFSET NULL,
    [CompletedAtUtc] DATETIMEOFFSET NULL,
    [TotalProcessingMs] BIGINT NOT NULL DEFAULT (0)
);
GO

-- BatchItems table
CREATE TABLE [dbo].[BatchItems] (
    [Id] BIGINT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [BatchJobId] UNIQUEIDENTIFIER NOT NULL,
    [Ip] NVARCHAR(64) NOT NULL,
    [Status] INT NOT NULL DEFAULT (0),            -- Pending=0, Running=1, Succeeded=2, Failed=3
    [GeoLookupId] BIGINT NULL,
    [Error] NVARCHAR(512) NULL,
    [StartedAtUtc] DATETIMEOFFSET NULL,
    [CompletedAtUtc] DATETIMEOFFSET NULL,
    CONSTRAINT FK_BatchItems_BatchJobs FOREIGN KEY ([BatchJobId]) REFERENCES [dbo].[BatchJobs]([Id]) ON DELETE CASCADE,
    CONSTRAINT FK_BatchItems_GeoLookups FOREIGN KEY ([GeoLookupId]) REFERENCES [dbo].[GeoLookups]([Id])
);
GO
