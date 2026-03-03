namespace OrderSystem.Services;

/// <summary>
/// Payment service - processes payment transactions.
/// NOTE: This is a concrete class without an interface!
/// </summary>
public class PaymentService
{
    // Simulate a payment database
    private readonly Dictionary<int, decimal> _customerBalances = new()
    {
        { 1, 1000.00m },
        { 2, 500.00m },
        { 3, 100.00m }
    };
    
    /// <summary>
    /// Charges the customer.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="amount">Amount to charge</param>
    /// <returns>true if the payment succeeds, false otherwise</returns>
    public bool ProcessPayment(int customerId, decimal amount)
    {
        // Simulate delay (a real payment service would be slow)
        Thread.Sleep(200);
        
        if (!_customerBalances.ContainsKey(customerId))
            return false;
            
        if (_customerBalances[customerId] < amount)
            return false;
            
        _customerBalances[customerId] -= amount;
        Console.WriteLine($"[PaymentService] Charged {amount:C} from customer {customerId}");
        return true;
    }
    
    /// <summary>
    /// Refunds the customer.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <param name="amount">Amount to refund</param>
    /// <returns>true if the refund succeeds</returns>
    public bool RefundPayment(int customerId, decimal amount)
    {
        // Simulate delay
        Thread.Sleep(200);
        
        if (!_customerBalances.ContainsKey(customerId))
            return false;
            
        _customerBalances[customerId] += amount;
        Console.WriteLine($"[PaymentService] Refunded {amount:C} to customer {customerId}");
        return true;
    }
}
