namespace OrderSystem.Refactored.Services.Interfaces;

/// <summary>
/// Payment service interface.
/// 
/// ✅ GOOD EXAMPLE - An interface enables mocking!
/// 
/// Using an interface means you can create a mock object
/// in tests without needing a real payment service.
/// </summary>
public interface IPaymentService
{
    /// <summary>
    /// Charges the customer.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="amount">Amount to charge</param>
    /// <returns>true if the payment succeeds, false otherwise</returns>
    bool ProcessPayment(int customerId, decimal amount);
    
    /// <summary>
    /// Refunds the customer.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="amount">Amount to refund</param>
    /// <returns>true if the refund succeeds</returns>
    bool RefundPayment(int customerId, decimal amount);
}
