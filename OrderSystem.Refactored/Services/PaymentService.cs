using OrderSystem.Refactored.Services.Interfaces;

namespace OrderSystem.Refactored.Services;

/// <summary>
/// Concrete implementation of the payment service.
/// Implements the IPaymentService interface.
/// </summary>
public class PaymentService : IPaymentService
{
    private readonly Dictionary<int, decimal> _customerBalances = new()
    {
        { 1, 1000.00m },
        { 2, 500.00m },
        { 3, 100.00m }
    };
    
    public bool ProcessPayment(int customerId, decimal amount)
    {
        Thread.Sleep(100); // Simulate delay
        
        if (!_customerBalances.ContainsKey(customerId))
            return false;
            
        if (_customerBalances[customerId] < amount)
            return false;
            
        _customerBalances[customerId] -= amount;
        Console.WriteLine($"[PaymentService] Charged {amount:C} from customer {customerId}");
        return true;
    }
    
    public bool RefundPayment(int customerId, decimal amount)
    {
        Thread.Sleep(100); // Simulate delay
        
        if (!_customerBalances.ContainsKey(customerId))
            return false;
            
        _customerBalances[customerId] += amount;
        Console.WriteLine($"[PaymentService] Refunded {amount:C} to customer {customerId}");
        return true;
    }
}
