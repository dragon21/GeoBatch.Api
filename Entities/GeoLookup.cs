using System.ComponentModel.DataAnnotations;

namespace GeoBatch.Api.Entities;

public class GeoLookup
{
    [Key]
    public long Id { get; set; }
    [MaxLength(64)]
    public string Ip { get; set; } = default!;
    [MaxLength(4)]
    public string? CountryCode { get; set; }
    [MaxLength(128)]
    public string? CountryName { get; set; }
    [MaxLength(128)]
    public string? TimeZone { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
