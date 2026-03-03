using ShoppingCart.Models;

namespace ShoppingCart.Services;

/// <summary>
/// Discount service - manages discount codes.
/// 
/// ⚠️ NOTE: This is a concrete class without an interface!
/// Your task is to create an IDiscountService interface.
/// </summary>
public class DiscountService
{
    private readonly Dictionary<string, Discount> _discounts = new()
    {
        { "SUMMER10", new Discount { Code = "SUMMER10", Percentage = 10, ExpiryDate = DateTime.UtcNow.AddMonths(1), MinimumOrderAmount = 50 } },
        { "VIP20", new Discount { Code = "VIP20", Percentage = 20, ExpiryDate = DateTime.UtcNow.AddMonths(3), MinimumOrderAmount = 100 } },
        { "EXPIRED", new Discount { Code = "EXPIRED", Percentage = 50, ExpiryDate = DateTime.UtcNow.AddDays(-1), MinimumOrderAmount = 0 } } // Expired!
    };
    
    /// <summary>
    /// Gets discount code details.
    /// </summary>
    public Discount? GetDiscount(string code)
    {
        Thread.Sleep(50); // Simulate a database call
        
        if (string.IsNullOrWhiteSpace(code))
            return null;
            
        if (_discounts.TryGetValue(code.ToUpper(), out var discount))
        {
            Console.WriteLine($"[DiscountService] Discount code {code}: {discount.Percentage}%");
            return discount;
        }
        
        Console.WriteLine($"[DiscountService] Discount code {code} not found!");
        return null;
    }
    
    /// <summary>
    /// Checks whether a discount code is valid.
    /// </summary>
    public bool IsValidCode(string code)
    {
        var discount = GetDiscount(code);
        return discount != null && discount.IsValid;
    }
}
