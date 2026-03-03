using OrderSystem.Models;

namespace OrderSystem.Services;

/// <summary>
/// Order service - handles orders.
/// 
/// ⚠️ BAD EXAMPLE - TIGHT COUPLING! ⚠️
/// 
/// This class creates its dependencies directly (new PaymentService(), new InventoryService()).
/// This makes the class hard to test, because:
/// 1. You cannot replace dependencies with mock objects
/// 2. Tests use real services (slow, external)
/// 3. Tests are not isolated or repeatable
/// 
/// See the OrderSystem.Refactored project for a better implementation!
/// </summary>
public class OrderService
{
    // ❌ PROBLEM: Dependencies are created directly inside the class!
    // This is "tight coupling"
    private PaymentService _paymentService = new PaymentService();
    private InventoryService _inventoryService = new InventoryService();
    
    // Simulate an order list
    private List<Order> _orders = new List<Order>();
    private int _nextOrderId = 1;
    
    /// <summary>
    /// Processes an order.
    /// </summary>
    /// <param name="order">Order</param>
    /// <returns>true if the order succeeds</returns>
    public bool ProcessOrder(Order order)
    {
        // Validate order
        if (order.Quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(order));
            
        if (order.TotalPrice <= 0)
            throw new ArgumentException("TotalPrice must be positive", nameof(order));
        
        // 1. Check stock
        // ❌ PROBLEM: Calls the real InventoryService!
        if (!_inventoryService.CheckStock(order.ProductId, order.Quantity))
        {
            Console.WriteLine("[OrderService] Order failed: Product is out of stock");
            return false;
        }
        
        // 2. Charge payment
        // ❌ PROBLEM: Calls the real PaymentService!
        if (!_paymentService.ProcessPayment(order.CustomerId, order.TotalPrice))
        {
            Console.WriteLine("[OrderService] Order failed: Payment failed");
            return false;
        }
        
        // 3. Reduce stock
        _inventoryService.ReduceStock(order.ProductId, order.Quantity);
        
        // 4. Save order
        order.Id = _nextOrderId++;
        order.Status = "Completed";
        _orders.Add(order);
        
        Console.WriteLine($"[OrderService] Order #{order.Id} processed successfully!");
        return true;
    }
    
    /// <summary>
    /// Cancels an order.
    /// </summary>
    /// <param name="orderId">Order identifier</param>
    /// <returns>true if the cancellation succeeds</returns>
    public bool CancelOrder(int orderId)
    {
        var order = _orders.FirstOrDefault(o => o.Id == orderId);
        if (order == null)
            return false;
            
        if (order.Status == "Cancelled")
            return false;
        
        // Refund payment
        _paymentService.RefundPayment(order.CustomerId, order.TotalPrice);
        
        // Restore stock
        _inventoryService.AddStock(order.ProductId, order.Quantity);
        
        order.Status = "Cancelled";
        Console.WriteLine($"[OrderService] Order #{orderId} cancelled");
        return true;
    }
    
    /// <summary>
    /// Gets an order.
    /// </summary>
    /// <param name="orderId">Order identifier</param>
    /// <returns>Order or null</returns>
    public Order? GetOrder(int orderId)
    {
        return _orders.FirstOrDefault(o => o.Id == orderId);
    }
    
    /// <summary>
    /// Calculates the order total with a discount.
    /// </summary>
    /// <param name="unitPrice">Unit price</param>
    /// <param name="quantity">Quantity</param>
    /// <param name="discountPercent">Discount percentage (0-100)</param>
    /// <returns>Total price</returns>
    public decimal CalculateOrderTotal(decimal unitPrice, int quantity, decimal discountPercent = 0)
    {
        if (unitPrice < 0)
            throw new ArgumentException("UnitPrice cannot be negative", nameof(unitPrice));
        if (quantity < 0)
            throw new ArgumentException("Quantity cannot be negative", nameof(quantity));
        if (discountPercent < 0 || discountPercent > 100)
            throw new ArgumentException("DiscountPercent must be between 0 and 100", nameof(discountPercent));
            
        decimal subtotal = unitPrice * quantity;
        decimal discount = subtotal * (discountPercent / 100m);
        return subtotal - discount;
    }
}
