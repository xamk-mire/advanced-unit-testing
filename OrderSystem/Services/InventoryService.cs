namespace OrderSystem.Services;

/// <summary>
/// Inventory service - manages product stock.
/// NOTE: This is a concrete class without an interface!
/// </summary>
public class InventoryService
{
    // Simulate an inventory database
    private readonly Dictionary<int, int> _stock = new()
    {
        { 1, 100 },  // Product 1: 100 pcs
        { 2, 50 },   // Product 2: 50 pcs
        { 3, 0 },    // Product 3: Out of stock!
        { 4, 10 }    // Product 4: 10 pcs
    };
    
    /// <summary>
    /// Checks if there is enough stock.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="quantity">Required quantity</param>
    /// <returns>true if there is enough stock</returns>
    public bool CheckStock(int productId, int quantity)
    {
        // Simulate a database call (real one would be slow)
        Thread.Sleep(50);
        
        if (!_stock.ContainsKey(productId))
        {
            Console.WriteLine($"[InventoryService] Product {productId} not found!");
            return false;
        }
        
        bool hasStock = _stock[productId] >= quantity;
        Console.WriteLine($"[InventoryService] Product {productId}: {_stock[productId]} pcs in stock, " +
                          $"needed {quantity} -> {(hasStock ? "OK" : "NOT ENOUGH")}");
        return hasStock;
    }
    
    /// <summary>
    /// Reduces stock for a product.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="quantity">Quantity to reduce</param>
    public void ReduceStock(int productId, int quantity)
    {
        // Simulate a database call
        Thread.Sleep(50);
        
        if (_stock.ContainsKey(productId))
        {
            _stock[productId] -= quantity;
            Console.WriteLine($"[InventoryService] Reduced {quantity} pcs of product {productId}. " +
                              $"Remaining: {_stock[productId]} pcs");
        }
    }
    
    /// <summary>
    /// Adds stock for a product.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="quantity">Quantity to add</param>
    public void AddStock(int productId, int quantity)
    {
        // Simulate a database call
        Thread.Sleep(50);
        
        if (_stock.ContainsKey(productId))
        {
            _stock[productId] += quantity;
        }
        else
        {
            _stock[productId] = quantity;
        }
        
        Console.WriteLine($"[InventoryService] Added {quantity} pcs of product {productId}. " +
                          $"Now in stock: {_stock[productId]} pcs");
    }
}
