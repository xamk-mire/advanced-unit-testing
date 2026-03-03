using OrderSystem.Models;
using OrderSystem.Services;
using Xunit;

namespace OrderSystem.Tests;

/// <summary>
/// ⚠️ TIGHT COUPLING ISSUE DEMONSTRATED ⚠️
/// 
/// This test project shows why the OrderSystem project code is HARD to test.
/// 
/// Try running these tests and notice the problems:
/// 1. Tests are SLOW (Thread.Sleep in dependencies)
/// 2. Tests OUTPUT to the console (real services run)
/// 3. Tests are NOT ISOLATED (depend on a "database")
/// 4. You cannot easily test error cases
/// 
/// Run the tests with: dotnet test OrderSystem.Tests
/// </summary>
public class OrderServiceTests
{
    /// <summary>
    /// PROBLEM 1: This test is SLOW!
    /// 
    /// Notice how long the test takes - PaymentService and InventoryService
    /// contain Thread.Sleep() calls that simulate real services.
    /// 
    /// In the real world these would be database calls or API calls,
    /// which would take even longer.
    /// </summary>
    [Fact]
    public void ProcessOrder_DemonstraatioHitaudestaJaSivuVaikutuksista()
    {
        // Arrange
        var orderService = new OrderService();
        var order = new Order
        {
            CustomerId = 1,        // Customer has money (1000€)
            ProductId = 1,         // Product is in stock (100 pcs)
            Quantity = 2,
            TotalPrice = 100m
        };
        
        // Act
        // NOTE: This takes a long time because real services run!
        // Console output includes messages like "[PaymentService] Charged..."
        bool result = orderService.ProcessOrder(order);
        
        // Assert
        Assert.True(result);
        
        // PROBLEM: We don't know what actually happened!
        // - Was money actually charged?
        // - Was stock actually reduced?
        // - We cannot check because we cannot access the services!
    }

    /// <summary>
    /// PROBLEM 2: How to test the "out of stock" scenario?
    /// 
    /// We cannot control InventoryService behavior!
    /// We must know which product is "out of stock" in test data.
    /// </summary>
    [Fact]
    public void ProcessOrder_VarastoLopussa_PalautaaFalse()
    {
        // Arrange
        var orderService = new OrderService();
        var order = new Order
        {
            CustomerId = 1,
            ProductId = 3,         // Product 3 is "out of stock" in test data (0 pcs)
            Quantity = 1,
            TotalPrice = 50m
        };
        
        // Act
        bool result = orderService.ProcessOrder(order);
        
        // Assert
        Assert.False(result);
        
        // PROBLEM: The test depends on hard-coded test data!
        // If someone changes InventoryService data, the test breaks.
        // We cannot "mock" the inventory to be empty.
    }

    /// <summary>
    /// PROBLEM 3: How to test the "payment fails" scenario?
    /// 
    /// We cannot control PaymentService behavior!
    /// We must know which customer "has no money".
    /// </summary>
    [Fact]
    public void ProcessOrder_MaksuEpaonnistuu_PalautaaFalse()
    {
        // Arrange
        var orderService = new OrderService();
        var order = new Order
        {
            CustomerId = 999,      // Customer 999 is not in the "database"
            ProductId = 1,
            Quantity = 1,
            TotalPrice = 50m
        };
        
        // Act
        bool result = orderService.ProcessOrder(order);
        
        // Assert
        Assert.False(result);
        
        // PROBLEM: We cannot test scenarios where
        // - Customer has an account but not enough funds
        // - Payment service is temporarily down
        // - A network error occurs
        //
        // Because we cannot "mock" PaymentService!
    }

    /// <summary>
    /// PROBLEM 4: Tests are not isolated!
    /// 
    /// This test changes the "database" state (reduces stock).
    /// Subsequent tests see the modified state.
    /// </summary>
    [Fact]
    public void ProcessOrder_MuuttaaTietokantaaTilaa()
    {
        // Arrange
        var orderService = new OrderService();
        var order = new Order
        {
            CustomerId = 1,
            ProductId = 2,         // Product 2: 50 pcs in stock
            Quantity = 50,         // Buy everything!
            TotalPrice = 1000m
        };
        
        // Act
        bool result = orderService.ProcessOrder(order);
        
        // Assert
        Assert.True(result);
        
        // PROBLEM: Now product 2 is "out of stock" in this OrderService instance!
        // If tests run in a certain order, they can affect each other.
        //
        // Unit tests should be INDEPENDENT of each other!
    }

    /// <summary>
    /// PROBLEM 5: We cannot verify whether services were called correctly
    /// 
    /// Moq's Verify() does not work because we have no mock objects!
    /// </summary>
    [Fact]
    public void ProcessOrder_EmmeVoiVerifioida()
    {
        // Arrange
        var orderService = new OrderService();
        var order = new Order
        {
            CustomerId = 1,
            ProductId = 1,
            Quantity = 1,
            TotalPrice = 50m
        };
        
        // Act
        bool result = orderService.ProcessOrder(order);
        
        // Assert
        Assert.True(result);
        
        // PROBLEM: We would like to ensure that:
        // 
        // paymentMock.Verify(x => x.ProcessPayment(1, 50m), Times.Once);
        // inventoryMock.Verify(x => x.ReduceStock(1, 1), Times.Once);
        //
        // BUT WE CAN'T, because we have no mock objects!
        // OrderService creates PaymentService and InventoryService ITSELF.
    }

    /// <summary>
    /// ATTEMPT TO MOCK - DOES NOT WORK!
    /// 
    /// This example shows what happens when you try to mock.
    /// </summary>
    [Fact]
    public void DemonstraatioMockausEiToimi()
    {
        // Moq requires an INTERFACE to mock
        // We only have a concrete PaymentService class
        
        // This DOES NOT WORK:
        // var paymentMock = new Mock<PaymentService>();  // ❌ Moq cannot mock a concrete class
        
        // This WOULD WORK if we had an interface:
        // var paymentMock = new Mock<IPaymentService>(); // ✅ Works!
        
        // But OrderService does not use an interface, so we cannot inject a mock!
        
        // See the OrderSystem.Refactored project to learn how this is solved.
        
        Assert.True(true); // Test passes, but it doesn't actually test anything
    }
}

/// <summary>
/// SUMMARY: Why is tight coupling a problem?
/// 
/// 1. SLOW: Tests use real services (database, API)
/// 2. SIDE EFFECTS: Tests change system state
/// 3. NOT ISOLATED: Tests depend on external systems
/// 4. NOT REPEATABLE: The same test can give different results
/// 5. NOT CONTROLLABLE: You cannot test error cases
/// 6. NOT VERIFIABLE: You cannot verify what was called
/// 
/// SOLUTION: See the OrderSystem.Refactored project!
/// - Use interfaces (IPaymentService, IInventoryService)
/// - Use Dependency Injection
/// - Now you can mock dependencies!
/// </summary>
public class TightCouplingYhteenveto { }
