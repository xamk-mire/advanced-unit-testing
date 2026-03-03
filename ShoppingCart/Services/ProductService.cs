using ShoppingCart.Models;

namespace ShoppingCart.Services;

/// <summary>
/// Product service - manages product data.
/// 
/// ⚠️ NOTE: This is a concrete class without an interface!
/// Your task is to create an IProductService interface.
/// </summary>
public class ProductService
{
    private readonly Dictionary<int, Product> _products = new()
    {
        { 1, new Product { Id = 1, Name = "Laptop", Price = 999.99m, StockQuantity = 10, Category = "Electronics" } },
        { 2, new Product { Id = 2, Name = "Mouse", Price = 29.99m, StockQuantity = 50, Category = "Electronics" } },
        { 3, new Product { Id = 3, Name = "Keyboard", Price = 79.99m, StockQuantity = 30, Category = "Electronics" } },
        { 4, new Product { Id = 4, Name = "Monitor", Price = 349.99m, StockQuantity = 0, Category = "Electronics" } }, // Out of stock!
        { 5, new Product { Id = 5, Name = "Headphones", Price = 149.99m, StockQuantity = 20, Category = "Audio" } }
    };
    
    /// <summary>
    /// Gets a product by ID.
    /// </summary>
    public Product? GetProduct(int productId)
    {
        Thread.Sleep(50); // Simulate a database call
        
        if (_products.TryGetValue(productId, out var product))
        {
            Console.WriteLine($"[ProductService] Retrieved product: {product.Name}");
            return product;
        }
        
        Console.WriteLine($"[ProductService] Product {productId} not found!");
        return null;
    }
    
    /// <summary>
    /// Checks if there is enough stock.
    /// </summary>
    public bool IsInStock(int productId, int quantity)
    {
        Thread.Sleep(50);
        
        if (!_products.TryGetValue(productId, out var product))
            return false;
            
        return product.StockQuantity >= quantity;
    }
}
