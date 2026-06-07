using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TotalChainEcommerceApiNet.Domain.Enums;
using TotalChainEcommerceApiNet.Domain.Interfaces;

namespace TotalChainEcommerceApiNet.Infrastructure.Services;

public class ShipmentStatusBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ShipmentStatusBackgroundService> _logger;

    public ShipmentStatusBackgroundService(IServiceScopeFactory scopeFactory, ILogger<ShipmentStatusBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Shipment status background service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repo = scope.ServiceProvider.GetRequiredService<IShipmentRepository>();
                var now = DateTime.UtcNow;

                var outForDelivery = await repo.GetByStatus(ShipmentStatus.OutForDelivery);
                foreach (var shipment in outForDelivery)
                {
                    if (shipment.OutForDeliveryAt.HasValue &&
                        shipment.OutForDeliveryAt.Value.AddMinutes(1) <= now)
                    {
                        var midLat = (shipment.OriginLatitude + shipment.DestinationLatitude) / 2;
                        var midLng = (shipment.OriginLongitude + shipment.DestinationLongitude) / 2;

                        shipment.Status = ShipmentStatus.InTransit;
                        shipment.InTransitAt = now;
                        repo.Update(shipment);
                        _logger.LogInformation("Shipment {TrackingNumber} status changed to InTransit", shipment.TrackingNumber);
                    }
                }

                var inTransit = await repo.GetByStatus(ShipmentStatus.InTransit);
                foreach (var shipment in inTransit)
                {
                    if (shipment.OutForDeliveryAt.HasValue &&
                        shipment.OutForDeliveryAt.Value.AddMinutes(2) <= now)
                    {
                        shipment.Status = ShipmentStatus.Delivered;
                        shipment.DeliveredAt = now;
                        repo.Update(shipment);
                        _logger.LogInformation("Shipment {TrackingNumber} status changed to Delivered", shipment.TrackingNumber);
                    }
                }

                await repo.Save();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing shipment status updates");
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }
}
