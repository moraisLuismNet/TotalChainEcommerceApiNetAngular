using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Infrastructure.Services;

public class GeocodingService : IGeocodingService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _countryCodes;

    public GeocodingService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["OpenStreetMap:ApiKey"] ?? string.Empty;
        _countryCodes = configuration["OpenStreetMap:CountryCodes"] ?? string.Empty;

        if (!_httpClient.DefaultRequestHeaders.Contains("User-Agent"))
        {
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "TotalChainEcommerceApiNet");
        }
    }

    public async Task<(double Lat, double Lng)> GetCoordinates(string address)
    {
        if (string.IsNullOrWhiteSpace(address)) return (0, 0);

        var url = $"https://nominatim.openstreetmap.org/search?q={Uri.EscapeDataString(address)}&format=json&limit=1";

        if (!string.IsNullOrEmpty(_apiKey))
            url += $"&key={_apiKey}";

        if (!string.IsNullOrEmpty(_countryCodes))
            url += $"&countrycodes={_countryCodes}";

        var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode) return (0, 0);

        var content = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(content);
        var root = doc.RootElement;

        if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
        {
            var firstResult = root[0];
            string latStr = firstResult.GetProperty("lat").GetString() ?? "0";
            string lonStr = firstResult.GetProperty("lon").GetString() ?? "0";

            if (double.TryParse(latStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double lat) &&
                double.TryParse(lonStr, NumberStyles.Float, CultureInfo.InvariantCulture, out double lon))
            {
                return (lat, lon);
            }
        }

        return (0, 0);
    }

    public async Task<string> ReverseGeocode(double lat, double lng)
    {
        var url = $"https://nominatim.openstreetmap.org/reverse?format=json&lat={lat.ToString(CultureInfo.InvariantCulture)}&lon={lng.ToString(CultureInfo.InvariantCulture)}&zoom=18&addressdetails=1";

        try
        {
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return string.Empty;

            var content = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;

            return root.GetProperty("display_name").GetString() ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    public Task<double> CalculateDistance(double lat1, double lng1, double lat2, double lng2)
    {
        var R = 6371;
        var dLat = ToRadians(lat2 - lat1);
        var dLng = ToRadians(lng2 - lng1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(ToRadians(lat1)) * Math.Cos(ToRadians(lat2)) *
                Math.Sin(dLng / 2) * Math.Sin(dLng / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return Task.FromResult(R * c);
    }

    private static double ToRadians(double angle) => Math.PI * angle / 180.0;
}
