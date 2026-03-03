namespace OrderSystem.Refactored.Services.Interfaces;

/// <summary>
/// Inventory service interface.
/// 
/// ✅ GOOD EXAMPLE - An interface enables mocking!
/// </summary>
public interface IInventoryService
{
    /// <summary>
    /// Checks if there is enough stock.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="quantity">Required quantity</param>
    /// <returns>true if there is enough stock</returns>
    bool CheckStock(int productId, int quantity);
    
    /// <summary>
    /// Reduces stock for a product.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="quantity">Quantity to reduce</param>
    void ReduceStock(int productId, int quantity);
    
    /// <summary>
    /// Adds stock for a product.
    /// </summary>
    /// <param name="productId">Product identifier</param>
    /// <param name="quantity">Quantity to add</param>
    void AddStock(int productId, int quantity);
}
