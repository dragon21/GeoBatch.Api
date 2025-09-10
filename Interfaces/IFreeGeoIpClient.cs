using GeoBatch.Api.Models;

namespace GeoBatch.Api.Interfaces
{
    public interface IFreeGeoIpClient
    {
        Task<GeoResponse?> GetIPDataAsync(string ip, CancellationToken ct = default);
    }
}
