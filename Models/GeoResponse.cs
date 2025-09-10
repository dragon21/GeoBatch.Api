namespace GeoBatch.Api.Models;

public class GeoResponse
{
    public string Ip { get; init; }
    public string? CountryCode { get; init; }
    public string? CountryName { get; init; }
    public string? TimeZone { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }

    public GeoResponse(
        string ip,
        string? countryCode,
        string? countryName,
        string? timeZone,
        double? latitude,
        double? longitude)
    {
        Ip = ip;
        CountryCode = countryCode;
        CountryName = countryName;
        TimeZone = timeZone;
        Latitude = latitude;
        Longitude = longitude;
    }
}