namespace ShoppingCart.Models;

/// <summary>
/// Discount code model.
/// </summary>
public class Discount
{
    public string Code { get; set; } = string.Empty;
    public decimal Percentage { get; set; }
    public DateTime ExpiryDate { get; set; }
    public decimal MinimumOrderAmount { get; set; }
    
    /// <summary>
    /// Checks whether the discount code is valid.
    /// </summary>
    public bool IsValid => DateTime.UtcNow < ExpiryDate;
}
