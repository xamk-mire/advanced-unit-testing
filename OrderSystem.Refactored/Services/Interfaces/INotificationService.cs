namespace OrderSystem.Refactored.Services.Interfaces;

/// <summary>
/// Notification service interface.
/// 
/// ✅ GOOD EXAMPLE - An interface enables mocking!
/// 
/// Without an interface, tests would send real emails!
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Sends an order confirmation to the customer.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="orderId">Order identifier</param>
    void SendOrderConfirmation(int customerId, int orderId);
    
    /// <summary>
    /// Sends a cancellation confirmation to the customer.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="orderId">Order identifier</param>
    void SendCancellationConfirmation(int customerId, int orderId);
    
    /// <summary>
    /// Sends an error notification.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="message">Error message</param>
    void SendErrorNotification(int customerId, string message);
}
