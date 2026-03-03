using Moq;
using OrderSystem.Refactored.Models;
using OrderSystem.Refactored.Services;
using OrderSystem.Refactored.Services.Interfaces;
using Xunit;

namespace OrderSystem.Refactored.Tests;

/// <summary>
/// Tests for the OrderService class.
/// 
/// This file contains:
/// - Ready-made example tests (learn from these!)
/// - TODO comments for tests you need to write
/// 
/// Goal: Write at least 8 tests!
/// </summary>
public class OrderServiceTests
{
    // Shared mock objects
    private readonly Mock<IPaymentService> _paymentMock;
    private readonly Mock<IInventoryService> _inventoryMock;
    private readonly Mock<INotificationService> _notificationMock;
    private readonly OrderService _orderService;
    
    /// <summary>
    /// Constructor - runs before each test.
    /// Creates new mock objects and an OrderService instance.
    /// </summary>
    public OrderServiceTests()
    {
        _paymentMock = new Mock<IPaymentService>();
        _inventoryMock = new Mock<IInventoryService>();
        _notificationMock = new Mock<INotificationService>();
        
        _orderService = new OrderService(
            _paymentMock.Object,
            _inventoryMock.Object,
            _notificationMock.Object);
    }
    
    /// <summary>
    /// Helper method: creates a test order.
    /// </summary>
    private Order CreateTestOrder(
        int id = 0, 
        int customerId = 123, 
        int productId = 456, 
        int quantity = 2, 
        decimal totalPrice = 100m)
    {
        return new Order
        {
            Id = id,
            CustomerId = customerId,
            ProductId = productId,
            Quantity = quantity,
            TotalPrice = totalPrice
        };
    }

    #region READY-MADE EXAMPLE TESTS - Learn from these!

    /// <summary>
    /// Example 1: Happy path - everything goes well.
    /// 
    /// This test shows how to:
    /// 1. Create mocks and configure them (Setup + Returns)
    /// 2. Call the method under test
    /// 3. Check the result (Assert)
    /// 4. Verify the right methods were called (Verify)
    /// </summary>
    [Fact]
    public void ProcessOrder_ValidOrder_ReturnsTrue()
    {
        // Arrange - Prepare mocks to return a successful result
        _inventoryMock.Setup(x => x.CheckStock(It.IsAny<int>(), It.IsAny<int>()))
                      .Returns(true);
        _paymentMock.Setup(x => x.ProcessPayment(It.IsAny<int>(), It.IsAny<decimal>()))
                    .Returns(true);
        
        var order = CreateTestOrder();
        
        // Act
        bool result = _orderService.ProcessOrder(order);
        
        // Assert - Check the return value
        Assert.True(result);
        
        // Verify - Ensure methods were called correctly
        _inventoryMock.Verify(x => x.CheckStock(456, 2), Times.Once);
        _paymentMock.Verify(x => x.ProcessPayment(123, 100m), Times.Once);
        _inventoryMock.Verify(x => x.ReduceStock(456, 2), Times.Once);
        _notificationMock.Verify(x => x.SendOrderConfirmation(123, It.IsAny<int>()), Times.Once);
    }

    /// <summary>
    /// Example 2: Out of stock - order fails.
    /// 
    /// This test shows how to test an error case:
    /// - CheckStock returns false
    /// - ProcessOrder returns false
    /// - Payment is NOT attempted (Times.Never)
    /// </summary>
    [Fact]
    public void ProcessOrder_OutOfStock_ReturnsFalse()
    {
        // Arrange - Inventory returns false
        _inventoryMock.Setup(x => x.CheckStock(It.IsAny<int>(), It.IsAny<int>()))
                      .Returns(false);
        
        var order = CreateTestOrder();
        
        // Act
        bool result = _orderService.ProcessOrder(order);
        
        // Assert
        Assert.False(result);
        
        // Verify - Payment must NOT be attempted when out of stock!
        _paymentMock.Verify(x => x.ProcessPayment(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        _inventoryMock.Verify(x => x.ReduceStock(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        
        // Error notification is sent
        _notificationMock.Verify(x => x.SendErrorNotification(123, "Out of stock"), Times.Once);
    }

    /// <summary>
    /// Example 3: Exception testing - invalid quantity.
    /// 
    /// This test shows how to test that a method throws an exception.
    /// </summary>
    [Fact]
    public void ProcessOrder_ZeroQuantity_ThrowsArgumentException()
    {
        // Arrange
        var order = CreateTestOrder(quantity: 0);
        
        // Act & Assert - Expect ArgumentException
        Assert.Throws<ArgumentException>(() => _orderService.ProcessOrder(order));
    }

    #endregion

    #region TASK: Write these tests!

    // ============================================================
    // TODO 1: ProcessOrder_PaymentFails_ReturnsFalse
    // ============================================================
    // Scenario: Stock OK, but payment fails
    // - CheckStock returns true
    // - ProcessPayment returns false
    // Expectations:
    // - ProcessOrder returns false
    // - Stock is NOT reduced (Times.Never)
    // - Error notification is sent
    //
    // WRITE THE TEST HERE:
    
    [Fact]
    public void ProcessOrder_PaymentFails_ReturnsFalse()
    {
        // TODO: Implement the test!
        // Tip: Use ProcessOrder_OutOfStock_ReturnsFalse as a model
        
        // Arrange
        
        // Act
        
        // Assert
        
        throw new NotImplementedException("Write the test!");
    }

    // ============================================================
    // TODO 2: ProcessOrder_NegativePrice_ThrowsArgumentException
    // ============================================================
    // Scenario: Order price is negative
    // Expectations:
    // - Throws ArgumentException
    //
    // WRITE THE TEST HERE:
    
    [Fact]
    public void ProcessOrder_NegativePrice_ThrowsArgumentException()
    {
        // TODO: Implement the test!
        
        throw new NotImplementedException("Write the test!");
    }

    // ============================================================
    // TODO 3: ProcessOrder_NullOrder_ThrowsArgumentNullException
    // ============================================================
    // Scenario: Order is null
    // Expectations:
    // - Throws ArgumentNullException
    //
    // WRITE THE TEST HERE:
    
    [Fact]
    public void ProcessOrder_NullOrder_ThrowsArgumentNullException()
    {
        // TODO: Implement the test!
        
        throw new NotImplementedException("Write the test!");
    }

    // ============================================================
    // TODO 4: CancelOrder_ValidOrder_RefundsPaymentAndRestoresStock
    // ============================================================
    // Scenario: Cancel an existing order
    // - First ProcessOrder successfully
    // - Then CancelOrder
    // Expectations:
    // - CancelOrder returns true
    // - RefundPayment is called
    // - AddStock is called
    // - SendCancellationConfirmation is called
    //
    // WRITE THE TEST HERE:
    
    [Fact]
    public void CancelOrder_ValidOrder_RefundsPaymentAndRestoresStock()
    {
        // TODO: Implement the test!
        // Tip: First create an order (ProcessOrder), then cancel it (CancelOrder)
        
        throw new NotImplementedException("Write the test!");
    }

    // ============================================================
    // TODO 5: CancelOrder_NonExistingOrder_ReturnsFalse
    // ============================================================
    // Scenario: Try to cancel an order that does not exist
    // Expectations:
    // - CancelOrder returns false
    // - RefundPayment is NOT called
    //
    // WRITE THE TEST HERE:
    
    [Fact]
    public void CancelOrder_NonExistingOrder_ReturnsFalse()
    {
        // TODO: Implement the test!
        
        throw new NotImplementedException("Write the test!");
    }

    #endregion

    #region BONUS TASKS (optional)

    // ============================================================
    // BONUS 1: CalculateOrderTotal_WithDiscount_CalculatesCorrectly
    // ============================================================
    // Test discount calculation with multiple values using [Theory] and [InlineData]
    // Example: 100€ * 2 pcs = 200€, 10% discount = 180€
    //
    // WRITE THE TEST HERE:
    
    [Theory]
    [InlineData(100, 2, 0, 200)]      // No discount
    [InlineData(100, 2, 10, 180)]     // 10% discount
    [InlineData(50, 4, 25, 150)]      // 25% discount
    [InlineData(100, 1, 100, 0)]      // 100% discount (free)
    public void CalculateOrderTotal_WithDiscount_CalculatesCorrectly(
        decimal unitPrice, int quantity, decimal discountPercent, decimal expected)
    {
        // TODO: Implement the test!
        
        throw new NotImplementedException("Write the test!");
    }

    // ============================================================
    // BONUS 2: CalculateOrderTotal_InvalidDiscountPercent_ThrowsArgumentException
    // ============================================================
    // Test invalid discount percentages (e.g., -10, 110)
    //
    // WRITE THE TEST HERE:
    
    [Theory]
    [InlineData(-10)]
    [InlineData(110)]
    [InlineData(-1)]
    [InlineData(101)]
    public void CalculateOrderTotal_InvalidDiscountPercent_ThrowsArgumentException(decimal discountPercent)
    {
        // TODO: Implement the test!
        
        throw new NotImplementedException("Write the test!");
    }

    #endregion
}
