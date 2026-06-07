namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IGeocodingService
{
    Task<(double Lat, double Lng)> GetCoordinates(string address);
    Task<string> ReverseGeocode(double lat, double lng);
    Task<double> CalculateDistance(double lat1, double lng1, double lat2, double lng2);
}
