using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Application.Helpers;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Enums;
using TotalChainEcommerceApiNet.Domain.Interfaces;

namespace TotalChainEcommerceApiNet.Application.Services;

public class ShipmentService : IShipmentService
{
    private readonly IShipmentRepository _shipmentRepository;
    private readonly IGeocodingService _geocodingService;

    public ShipmentService(IShipmentRepository shipmentRepository, IGeocodingService geocodingService)
    {
        _shipmentRepository = shipmentRepository;
        _geocodingService = geocodingService;
    }

    public async Task<ShipmentDTO> CreateShipment(int orderId, string userEmail, string destinationAddress)
    {
        var now = DateTime.UtcNow;
        var trackingNumber = GenerateTrackingNumber();

        var (originLat, originLng) = GeocodingHelper.GetOriginCoordinates();
        var (destLat, destLng) = await GeocodingHelper.GetDestinationCoordinates(destinationAddress, _geocodingService);

        var shipment = new Shipment
        {
            OrderId = orderId,
            TrackingNumber = trackingNumber,
            Status = ShipmentStatus.OutForDelivery,
            CreatedAt = now,
            OutForDeliveryAt = now,
            OriginAddress = GeocodingHelper.DefaultOriginAddress,
            DestinationAddress = destinationAddress,
            OriginLatitude = originLat,
            OriginLongitude = originLng,
            DestinationLatitude = destLat,
            DestinationLongitude = destLng,
            UserEmail = userEmail
        };

        await _shipmentRepository.Add(shipment);
        await _shipmentRepository.Save();

        return ToDTO(shipment);
    }

    public async Task<ShipmentDTO?> GetByOrderId(int orderId)
    {
        var shipment = await _shipmentRepository.GetByOrderId(orderId);
        return shipment == null ? null : ToDTO(shipment);
    }

    public async Task<ShipmentDTO?> GetByTrackingNumber(string trackingNumber)
    {
        var shipment = await _shipmentRepository.GetByTrackingNumber(trackingNumber);
        return shipment == null ? null : ToDTO(shipment);
    }

    public async Task<IEnumerable<ShipmentDTO>> GetByUserEmail(string userEmail)
    {
        var shipments = await _shipmentRepository.GetByUserEmail(userEmail);
        return shipments.Select(ToDTO);
    }

    public async Task<IEnumerable<ShipmentDTO>> GetAll()
    {
        var shipments = await _shipmentRepository.GetAll();
        return shipments.Select(ToDTO);
    }

    private static string GenerateTrackingNumber()
    {
        var now = DateTime.UtcNow;
        var random = Guid.NewGuid().ToString("N")[..6].ToUpper();
        return $"TCE-{now:yyyyMMdd}-{random}";
    }

    private static ShipmentDTO ToDTO(Shipment s)
    {
        return new ShipmentDTO
        {
            Id = s.Id,
            OrderId = s.OrderId,
            TrackingNumber = s.TrackingNumber,
            Status = s.Status.ToString(),
            OriginAddress = s.OriginAddress,
            DestinationAddress = s.DestinationAddress,
            OriginLatitude = s.OriginLatitude,
            OriginLongitude = s.OriginLongitude,
            DestinationLatitude = s.DestinationLatitude,
            DestinationLongitude = s.DestinationLongitude,
            CreatedAt = s.CreatedAt,
            OutForDeliveryAt = s.OutForDeliveryAt,
            InTransitAt = s.InTransitAt,
            DeliveredAt = s.DeliveredAt,
            UserEmail = s.UserEmail,

        };
    }
}
