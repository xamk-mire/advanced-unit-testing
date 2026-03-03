namespace OrderSystem.Refactored.Models;

/// <summary>
/// Order model - contains order details.
/// </summary>
public class Order
{
    /// <summary>
    /// Unique order identifier.
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Customer identifier.
    /// </summary>
    public int CustomerId { get; set; }
    
    /// <summary>
    /// Product identifier.
    /// </summary>
    public int ProductId { get; set; }
    
    /// <summary>
    /// Quantity ordered.
    /// </summary>
    public int Quantity { get; set; }
    
    /// <summary>
    /// Total order price.
    /// </summary>
    public decimal TotalPrice { get; set; }
    
    /// <summary>
    /// Order creation time.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    /// <summary>
    /// Order status (e.g., "Pending", "Completed", "Cancelled").
    /// </summary>
    public string Status { get; set; } = "Pending";
}
