using TotalChainEcommerceApiNet.Domain.Enums;

namespace TotalChainEcommerceApiNet.Domain.Entities;

public class Shipment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string TrackingNumber { get; set; } = null!;
    public ShipmentStatus Status { get; set; } = ShipmentStatus.OutForDelivery;
    public DateTime CreatedAt { get; set; }
    public DateTime? OutForDeliveryAt { get; set; }
    public DateTime? InTransitAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public string OriginAddress { get; set; } = null!;
    public string DestinationAddress { get; set; } = null!;
    public double OriginLatitude { get; set; }
    public double OriginLongitude { get; set; }
    public double DestinationLatitude { get; set; }
    public double DestinationLongitude { get; set; }
    public string UserEmail { get; set; } = null!;

    public Order Order { get; set; } = null!;
}
