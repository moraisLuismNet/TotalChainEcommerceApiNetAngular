namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface INotificationService
{
    Task ScheduleDeliveryNotificationAsync(int orderId, string phoneNumber, string customerName);
    Task ProcessPendingAsync();
}
