using GeoBatch.Api.Interfaces;
using GeoBatch.Api.Models;

namespace GeoBatch.Api.Services;

public class FreeGeoIpClient : IFreeGeoIpClient
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;

    public FreeGeoIpClient(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<GeoResponse?> GetIPDataAsync(string ip, CancellationToken ct = default)
    {
        var apiKey = _config["FreeGeoIp:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Ipbase API key is required.");

        // Build relative URL
        var relativeUrl = $"info?ip={ip}&language=en&apikey={Uri.EscapeDataString(apiKey)}";

        // Combine with BaseAddress for logging
        //var fullUrl = new Uri(_http.BaseAddress!, relativeUrl);
        //Console.WriteLine($"[Ipbase] GET {fullUrl}");

        // Perform request with relative URL (HttpClient will resolve it with BaseAddress)
        using var res = await _http.GetAsync(relativeUrl, ct);
        if (!res.IsSuccessStatusCode) return null;

        var raw = await res.Content.ReadFromJsonAsync<IpbaseResponse>(cancellationToken: ct);
        if (raw?.data is null) return null;

        return new GeoResponse(
            ip: raw.data.ip ?? ip,
            countryCode: raw.data.location?.country?.alpha2,
            countryName: raw.data.location?.country?.name,
            timeZone: raw.data.timezone?.id
                      ?? raw.data.location?.country?.timezones?.FirstOrDefault(),
            latitude: raw.data.location?.latitude,
            longitude: raw.data.location?.longitude
        );
    }

    private sealed class IpbaseResponse
    {
        public IpbaseData? data { get; set; }
    }

    private sealed class IpbaseData
    {
        public string? ip { get; set; }
        public IpbaseLocation? location { get; set; }
        public IpbaseTimezone? timezone { get; set; }
    }

    private sealed class IpbaseLocation
    {
        public double? latitude { get; set; }
        public double? longitude { get; set; }
        public IpbaseCountry? country { get; set; }
    }

    private sealed class IpbaseCountry
    {
        public string? alpha2 { get; set; }
        public string? name { get; set; }
        public List<string>? timezones { get; set; }
    }

    private sealed class IpbaseTimezone
    {
        public string? id { get; set; }
    }

}
