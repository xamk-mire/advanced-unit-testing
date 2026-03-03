using ShoppingCart.Models;

namespace ShoppingCart.Services;

/// <summary>
/// Shopping cart service - manages the cart.
/// 
/// ⚠️ BAD EXAMPLE - TIGHT COUPLING! ⚠️
/// 
/// This class creates its dependencies directly.
/// 
/// YOUR TASK:
/// 1. Create interfaces: IProductService, IDiscountService, ILogger
/// 2. Change this class to use interfaces
/// 3. Add a constructor that receives dependencies
/// 4. Write tests in the ShoppingCart.Tests project
/// </summary>
public class ShoppingCartService
{
    // ❌ PROBLEM: Dependencies are created directly inside the class!
    private ProductService _productService = new ProductService();
    private DiscountService _discountService = new DiscountService();
    private LoggingService _loggingService = new LoggingService();
    
    // Cart contents
    private readonly List<CartItem> _items = new();
    
    /// <summary>
    /// Adds a product to the cart.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="quantity">Quantity to add</param>
    public void AddItem(int productId, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive", nameof(quantity));
        
        // Get product
        var product = _productService.GetProduct(productId);
        if (product == null)
            throw new ArgumentException("Product not found", nameof(productId));
        
        // Check stock
        if (product.StockQuantity < quantity)
            throw new InvalidOperationException($"Not enough stock. Available: {product.StockQuantity}");
        
        // Check if the product is already in the cart
        var existingItem = _items.FirstOrDefault(i => i.ProductId == productId);
        if (existingItem != null)
        {
            // Check total quantity
            if (product.StockQuantity < existingItem.Quantity + quantity)
                throw new InvalidOperationException("Not enough stock for total quantity");
                
            existingItem.Quantity += quantity;
            _loggingService.Log($"Updated {product.Name}: now {existingItem.Quantity} in cart");
        }
        else
        {
            _items.Add(new CartItem
            {
                ProductId = productId,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = quantity
            });
            _loggingService.Log($"Added {quantity}x {product.Name} to cart");
        }
    }
    
    /// <summary>
    /// Removes a product from the cart.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <returns>true if the product was removed, false if not found</returns>
    public bool RemoveItem(int productId)
    {
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            return false;
            
        _items.Remove(item);
        _loggingService.Log($"Removed {item.ProductName} from cart");
        return true;
    }
    
    /// <summary>
    /// Updates the product quantity in the cart.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="newQuantity">New quantity</param>
    public void UpdateQuantity(int productId, int newQuantity)
    {
        if (newQuantity < 0)
            throw new ArgumentException("Quantity cannot be negative", nameof(newQuantity));
            
        if (newQuantity == 0)
        {
            RemoveItem(productId);
            return;
        }
        
        var item = _items.FirstOrDefault(i => i.ProductId == productId);
        if (item == null)
            throw new InvalidOperationException("Item not in cart");
        
        // Check stock
        var product = _productService.GetProduct(productId);
        if (product != null && product.StockQuantity < newQuantity)
            throw new InvalidOperationException("Not enough stock");
            
        item.Quantity = newQuantity;
        _loggingService.Log($"Updated {item.ProductName} quantity to {newQuantity}");
    }
    
    /// <summary>
    /// Clears the cart.
    /// </summary>
    public void ClearCart()
    {
        _items.Clear();
        _loggingService.Log("Cart cleared");
    }
    
    /// <summary>
    /// Calculates the cart total.
    /// </summary>
    /// <param name="discountCode">Optional discount code</param>
    /// <returns>Total price after discount</returns>
    public decimal CalculateTotal(string? discountCode = null)
    {
        if (!_items.Any())
            return 0;
            
        decimal subtotal = _items.Sum(i => i.TotalPrice);
        
        if (!string.IsNullOrEmpty(discountCode))
        {
            var discount = _discountService.GetDiscount(discountCode);
            if (discount != null && discount.IsValid)
            {
                // Check minimum order amount
                if (subtotal >= discount.MinimumOrderAmount)
                {
                    decimal discountAmount = subtotal * (discount.Percentage / 100m);
                    subtotal -= discountAmount;
                    _loggingService.Log($"Applied discount {discountCode}: -{discountAmount:C}");
                }
                else
                {
                    _loggingService.Log($"Discount {discountCode} requires minimum order of {discount.MinimumOrderAmount:C}");
                }
            }
            else
            {
                _loggingService.Log($"Invalid or expired discount code: {discountCode}");
            }
        }
        
        return subtotal;
    }
    
    /// <summary>
    /// Returns the cart contents.
    /// </summary>
    public List<CartItem> GetItems() => _items.ToList();
    
    /// <summary>
    /// Returns the total number of items in the cart.
    /// </summary>
    public int GetItemCount() => _items.Sum(i => i.Quantity);
    
    /// <summary>
    /// Checks whether the cart is empty.
    /// </summary>
    public bool IsEmpty() => !_items.Any();
}
