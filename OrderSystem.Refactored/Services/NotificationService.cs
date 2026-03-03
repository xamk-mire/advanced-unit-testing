using OrderSystem.Refactored.Services.Interfaces;

namespace OrderSystem.Refactored.Services;

/// <summary>
/// Concrete implementation of the notification service.
/// Implements the INotificationService interface.
/// </summary>
public class NotificationService : INotificationService
{
    public void SendOrderConfirmation(int customerId, int orderId)
    {
        Thread.Sleep(200); // Simulate sending an email
        Console.WriteLine($"[NotificationService] Order confirmation sent to customer {customerId} " +
                          $"(order #{orderId})");
    }
    
    public void SendCancellationConfirmation(int customerId, int orderId)
    {
        Thread.Sleep(200);
        Console.WriteLine($"[NotificationService] Cancellation confirmation sent to customer {customerId} " +
                          $"(order #{orderId})");
    }
    
    public void SendErrorNotification(int customerId, string message)
    {
        Thread.Sleep(200);
        Console.WriteLine($"[NotificationService] Error notification sent to customer {customerId}: {message}");
    }
}
