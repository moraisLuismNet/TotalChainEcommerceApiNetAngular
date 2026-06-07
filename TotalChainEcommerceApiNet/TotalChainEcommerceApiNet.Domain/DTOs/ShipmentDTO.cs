namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record ShipmentDTO
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string TrackingNumber { get; set; } = null!;
    public string Status { get; set; } = null!;
    public string OriginAddress { get; set; } = null!;
    public string DestinationAddress { get; set; } = null!;
    public double OriginLatitude { get; set; }
    public double OriginLongitude { get; set; }
    public double DestinationLatitude { get; set; }
    public double DestinationLongitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? OutForDeliveryAt { get; set; }
    public DateTime? InTransitAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public string UserEmail { get; set; } = null!;
}
