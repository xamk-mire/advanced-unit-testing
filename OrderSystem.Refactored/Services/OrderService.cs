using OrderSystem.Refactored.Models;
using OrderSystem.Refactored.Services.Interfaces;

namespace OrderSystem.Refactored.Services;

/// <summary>
/// Order service - handles orders.
/// 
/// ✅ GOOD EXAMPLE - DEPENDENCY INJECTION! ✅
/// 
/// This class uses interfaces and receives dependencies in the constructor.
/// This makes the class easy to test, because:
/// 1. You can replace dependencies with mock objects
/// 2. Tests do not use real services
/// 3. Tests are fast, isolated, and repeatable
/// </summary>
public class OrderService
{
    // ✅ SOLUTION: Dependencies are interfaces!
    private readonly IPaymentService _paymentService;
    private readonly IInventoryService _inventoryService;
    private readonly INotificationService _notificationService;
    
    // Order list (could also be an IOrderRepository)
    private readonly List<Order> _orders = new();
    private int _nextOrderId = 1;
    
    /// <summary>
    /// Constructor - dependencies are injected from the outside.
    /// This is called "Constructor Injection" or "Dependency Injection".
    /// </summary>
    /// <param name="paymentService">Payment service</param>
    /// <param name="inventoryService">Inventory service</param>
    /// <param name="notificationService">Notification service</param>
    public OrderService(
        IPaymentService paymentService, 
        IInventoryService inventoryService,
        INotificationService notificationService)
    {
        // Ensure dependencies are not null
        _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
        _inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
    }
    
    /// <summary>
    /// Processes an order.
    /// </summary>
    /// <param name="order">Order</param>
    /// <returns>true if the order succeeds</returns>
    public bool ProcessOrder(Order order)
    {
        // Validate order
        if (order == null)
            throw new ArgumentNullException(nameof(order));
            
        if (order.Quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(order));
            
        if (order.TotalPrice <= 0)
            throw new ArgumentException("TotalPrice must be positive", nameof(order));
        
        // 1. Check stock
        // ✅ Calls an interface - can be mocked!
        if (!_inventoryService.CheckStock(order.ProductId, order.Quantity))
        {
            _notificationService.SendErrorNotification(order.CustomerId, "Out of stock");
            return false;
        }
        
        // 2. Charge payment
        // ✅ Calls an interface - can be mocked!
        if (!_paymentService.ProcessPayment(order.CustomerId, order.TotalPrice))
        {
            _notificationService.SendErrorNotification(order.CustomerId, "Payment failed");
            return false;
        }
        
        // 3. Reduce stock
        _inventoryService.ReduceStock(order.ProductId, order.Quantity);
        
        // 4. Save order
        order.Id = _nextOrderId++;
        order.Status = "Completed";
        _orders.Add(order);
        
        // 5. Send confirmation
        _notificationService.SendOrderConfirmation(order.CustomerId, order.Id);
        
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
        
        // Send cancellation confirmation
        _notificationService.SendCancellationConfirmation(order.CustomerId, orderId);
        
        order.Status = "Cancelled";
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
    
    /// <summary>
    /// Gets the customer's orders.
    /// </summary>
    /// <param name="customerId">Customer identifier</param>
    /// <returns>List of orders</returns>
    public List<Order> GetOrdersByCustomer(int customerId)
    {
        return _orders.Where(o => o.CustomerId == customerId).ToList();
    }
    
    /// <summary>
    /// Gets all orders.
    /// </summary>
    /// <returns>List of all orders</returns>
    public List<Order> GetAllOrders()
    {
        return _orders.ToList();
    }
}
