# Unit Testing - Testing Objects and Mocking

This exercise is a continuation of the [UnitTestingBasics](../UnitTestingBasics/README.md) task. You will learn to test classes that have dependencies on other classes, using **interfaces** and the **Moq** mocking library.

## Prerequisites

Before this exercise you should understand:

- Unit testing basics (xUnit, AAA model, Assert)
- TDD principles (RED-GREEN-REFACTOR)
- Interfaces in C#

## Objectives

After this exercise you will be able to:

- Identify the **tight coupling** problem and understand why it makes testing harder
- Refactor code to use **interfaces** and **dependency injection**
- Use **Moq** to mock dependencies
- Write tests for classes with external dependencies
- Use the `Setup`, `Returns`, and `Verify` methods

## Exercise Structure

| Part   | Topic                        | Duration           | Type |
| ------ | ---------------------------- | ------------------ | ---- |
| PART 1 | Problem - Tight Coupling     | Guided analysis    |
| PART 2 | Solution - Interfaces and DI | Guided refactoring |
| PART 3 | Mocking with Moq             | Guided + practice  |
| PART 4 | Applied exercise             | Independent        |
| PART 5 | Theory                       | Questions          |

---

## Getting Started

### 1. Open the project

**In Visual Studio:**

1. Open the `UnitTestingObjects.sln` file
2. Solution Explorer shows several projects:
   - `OrderSystem` - Bad example (tight coupling)
   - `OrderSystem.Tests` - Test project that demonstrates the problems
   - `OrderSystem.Refactored` - Good example (interfaces)
   - `OrderSystem.Refactored.Tests` - Test project (mocking practice)
   - `ShoppingCart` - Applied exercise

**OR from the command line:**

```bash
cd Assigments/UnitTestingObjects
dotnet build
```

### 2. Explore the projects

Go through the projects in this order - they tell the story from bad code to good code!

---

## PART 1: The Problem - Why is the code hard to test?

### Goal

Understand why **tight coupling** makes code hard to test.

### Task 1.1: Review the problematic code

Open the `OrderSystem` project and review the files:

```
OrderSystem/
├── Models/
│   └── Order.cs           # Order model
└── Services/
    ├── OrderService.cs    # Main class (BAD!)
    ├── PaymentService.cs  # Payment service
    └── InventoryService.cs # Inventory service
```

**Open `OrderService.cs` and inspect the code:**

```csharp
public class OrderService
{
    // PROBLEM: Dependencies are created directly inside the class!
    private PaymentService _paymentService = new PaymentService();
    private InventoryService _inventoryService = new InventoryService();

    public bool ProcessOrder(Order order)
    {
        // Check stock
        if (!_inventoryService.CheckStock(order.ProductId, order.Quantity))
            return false;

        // Charge payment
        if (!_paymentService.ProcessPayment(order.CustomerId, order.TotalPrice))
            return false;

        // Reduce stock
        _inventoryService.ReduceStock(order.ProductId, order.Quantity);
        return true;
    }
}
```

### Task 1.2: Run the tests and see the issues

Open the `OrderSystem.Tests` project and review the tests. Then run them:

```bash
dotnet test OrderSystem.Tests --verbosity normal
```

**Notice:**

- Tests are **slow** (Thread.Sleep simulates real services)
- The console prints messages (real services are running!)
- Tests change the "database" state

**Problems demonstrated by the tests:**

1. **You cannot control `PaymentService` behavior**
   - How to test "payment fails"? You must know which customer is not in data!

2. **You cannot control `InventoryService` behavior**
   - How to test "out of stock"? You must know which product is out of stock in data!

3. **The test is slow and unreliable**
   - Depends on hard-coded test data
   - Not isolated or repeatable

4. **You cannot mock or verify**
   - Moq requires an interface - we only have a concrete class!

### Task 1.3: Identify the issue

Review `OrderSystem.Tests/OrderServiceTests.cs`. Read the comments in each test.

### Tight Coupling Problem

```
┌─────────────────┐
│  OrderService   │
│                 │
│  ┌───────────┐  │     Created directly
│  │ new       │──┼────► PaymentService
│  │ Payment   │  │     (real implementation)
│  │ Service() │  │
│  └───────────┘  │
│                 │
│  ┌───────────┐  │     Created directly
│  │ new       │──┼────► InventoryService
│  │ Inventory │  │     (real implementation)
│  │ Service() │  │
│  └───────────┘  │
│                 │
└─────────────────┘

PROBLEM: OrderService decides which classes to use itself.
         Test code cannot replace them!
```

---

## PART 2: The Solution - Interfaces and Dependency Injection

### Goal

Learn how **interfaces** and **dependency injection** solve the testability problem.

### Task 2.1: Review the refactored code

Open the `OrderSystem.Refactored` project and review the structure:

```
OrderSystem.Refactored/
├── Models/
│   └── Order.cs
└── Services/
    ├── Interfaces/
    │   ├── IPaymentService.cs    # NEW: Interface!
    │   ├── IInventoryService.cs  # NEW: Interface!
    │   └── INotificationService.cs
    ├── OrderService.cs           # Refactored version
    ├── PaymentService.cs
    ├── InventoryService.cs
    └── NotificationService.cs
```

### Task 2.2: Review the interfaces

**Open `IPaymentService.cs`:**

```csharp
public interface IPaymentService
{
    bool ProcessPayment(int customerId, decimal amount);
    bool RefundPayment(int customerId, decimal amount);
}
```

**Open `IInventoryService.cs`:**

```csharp
public interface IInventoryService
{
    bool CheckStock(int productId, int quantity);
    void ReduceStock(int productId, int quantity);
    void AddStock(int productId, int quantity);
}
```

### Task 2.3: Review the refactored OrderService

**Open `OrderService.cs` (refactored):**

```csharp
public class OrderService
{
    // Dependencies are now INTERFACES!
    private readonly IPaymentService _paymentService;
    private readonly IInventoryService _inventoryService;
    private readonly INotificationService _notificationService;

    // Dependency Injection: dependencies are provided via constructor
    public OrderService(
        IPaymentService paymentService,
        IInventoryService inventoryService,
        INotificationService notificationService)
    {
        _paymentService = paymentService;
        _inventoryService = inventoryService;
        _notificationService = notificationService;
    }

    public bool ProcessOrder(Order order)
    {
        // Same logic, but now uses interfaces!
        if (!_inventoryService.CheckStock(order.ProductId, order.Quantity))
            return false;

        if (!_paymentService.ProcessPayment(order.CustomerId, order.TotalPrice))
            return false;

        _inventoryService.ReduceStock(order.ProductId, order.Quantity);
        _notificationService.SendOrderConfirmation(order.CustomerId, order.Id);
        return true;
    }

    // Other methods...
}
```

### Why is this better?

```
┌─────────────────────┐
│    OrderService     │
│                     │
│  IPaymentService ◄──┼────┐
│  IInventoryService◄─┼────┤  Injected
│  INotification... ◄─┼────┤  from the outside
│                     │    │
└─────────────────────┘    │
                           │
        ┌──────────────────┴──────────────────┐
        │                                     │
        ▼                                     ▼
┌───────────────┐                    ┌───────────────┐
│  Production:  │                    │    Test:      │
│               │                    │               │
│ PaymentService│                    │ Mock<IPayment │
│ (real)        │                    │ Service>      │
└───────────────┘                    └───────────────┘

SOLUTION: OrderService does NOT decide which classes to use.
          The caller decides - can provide a mock!
```

### Task 2.4: Understand the difference

| Feature      | Tight Coupling (bad)      | Dependency Injection (good) |
| ------------ | ------------------------- | --------------------------- |
| Dependencies | Created with `new` inside | Provided in constructor     |
| Type         | Concrete class            | Interface                   |
| Testability  | Hard - cannot mock        | Easy - can mock             |
| Flexibility  | Rigid                     | Flexible                    |

---

## PART 3: Mocking with Moq

### Goal

Learn to use **Moq** to mock dependencies in tests.

### What is a Mock?

A **mock** is a "fake object" that replaces a real dependency in a test:

- You can define what it returns
- You can check whether it was called
- It doesn't do real actions (no charges, no emails)

### Moq basics

```csharp
// 1. Create a mock from an interface
Mock<IPaymentService> mockPayment = new Mock<IPaymentService>();

// 2. Define what the method returns (Setup + Returns)
mockPayment.Setup(x => x.ProcessPayment(It.IsAny<int>(), It.IsAny<decimal>()))
           .Returns(true);

// 3. Use the mock (.Object gives the actual object)
OrderService service = new OrderService(mockPayment.Object, ...);

// 4. Call the method under test
bool result = service.ProcessOrder(order);

// 5. Verify that the mock was called correctly (Verify)
mockPayment.Verify(x => x.ProcessPayment(123, 100m), Times.Once);
```

### Task 3.1: Review the provided tests

Open `OrderSystem.Refactored.Tests` and the file `OrderServiceTests.cs`.

Study the ready-made tests and understand how they work:

```csharp
[Fact]
public void ProcessOrder_ValidOrder_ReturnsTrue()
{
    // Arrange - create mocks
    var paymentMock = new Mock<IPaymentService>();
    var inventoryMock = new Mock<IInventoryService>();
    var notificationMock = new Mock<INotificationService>();

    // Configure mock behavior
    paymentMock.Setup(x => x.ProcessPayment(It.IsAny<int>(), It.IsAny<decimal>()))
               .Returns(true);
    inventoryMock.Setup(x => x.CheckStock(It.IsAny<int>(), It.IsAny<int>()))
                 .Returns(true);

    // Create the unit under test with mocks
    var orderService = new OrderService(
        paymentMock.Object,
        inventoryMock.Object,
        notificationMock.Object);

    var order = new Order
    {
        Id = 1,
        CustomerId = 123,
        ProductId = 456,
        Quantity = 2,
        TotalPrice = 100m
    };

    // Act
    bool result = orderService.ProcessOrder(order);

    // Assert
    Assert.True(result);

    // Verify that the right methods were called
    inventoryMock.Verify(x => x.CheckStock(456, 2), Times.Once);
    paymentMock.Verify(x => x.ProcessPayment(123, 100m), Times.Once);
    inventoryMock.Verify(x => x.ReduceStock(456, 2), Times.Once);
    notificationMock.Verify(x => x.SendOrderConfirmation(123, 1), Times.Once);
}
```

### Task 3.2: Write more tests

Open `OrderServiceTests.cs` and write tests for these scenarios:

#### Scenarios to test:

1. **ProcessOrder_OutOfStock_ReturnsFalse**
   - Stock is out (`CheckStock` returns false)
   - `ProcessOrder` returns false
   - Payment is NOT attempted

2. **ProcessOrder_PaymentFails_ReturnsFalse**
   - Stock OK, but payment fails
   - `ProcessOrder` returns false
   - Stock is NOT reduced

3. **CancelOrder_ValidOrder_RefundsPayment**
   - Cancel an existing order
   - Refund is processed (`RefundPayment`)
   - Stock is restored (`AddStock`)

4. **ProcessOrder_ZeroQuantity_ThrowsArgumentException**
   - Order with `Quantity = 0`
   - Throws `ArgumentException`

5. **GetOrderTotal_WithDiscount_CalculatesCorrectly**
   - Test discount calculation

#### Tips:

**Test that a method is NOT called:**

```csharp
paymentMock.Verify(x => x.ProcessPayment(It.IsAny<int>(), It.IsAny<decimal>()),
                   Times.Never);
```

**Test for an exception:**

```csharp
Assert.Throws<ArgumentException>(() => orderService.ProcessOrder(order));
```

**Use It.IsAny<T>() when the value does not matter:**

```csharp
mockService.Setup(x => x.Method(It.IsAny<int>())).Returns(true);
```

**Use an exact value when you want to verify it:**

```csharp
mockService.Verify(x => x.Method(123), Times.Once); // Exactly 123
```

### Task 3.3: Run the tests

```bash
dotnet test
```

**Goal:** At least 8 passing tests for the OrderService class.

### Moq quick reference

| Action              | Syntax                            | Explanation                  |
| ------------------- | --------------------------------- | ---------------------------- |
| Create mock         | `new Mock<IService>()`            | Creates a mock object        |
| Use mock            | `mock.Object`                     | Returns the mock object      |
| Setup               | `mock.Setup(x => x.Method(...))`  | Define method behavior       |
| Returns             | `.Returns(value)`                 | Return a value               |
| Throws              | `.Throws<Exception>()`            | Throw an exception           |
| Verify              | `mock.Verify(x => x.Method(...))` | Verify a call                |
| Times.Once          | `Times.Once`                      | Called once                  |
| Times.Never         | `Times.Never`                     | Not called                   |
| Times.Exactly(n)    | `Times.Exactly(2)`                | Called n times               |
| It.IsAny<T>()       | `It.IsAny<int>()`                 | Any value                    |
| It.Is<T>(predicate) | `It.Is<int>(x => x > 0)`          | Value that matches predicate |

---

## PART 4: Applied exercise - ShoppingCart

### Goal

Apply what you learned independently.

### Task 4.1: Review the ShoppingCart project

Open the `ShoppingCart` project and inspect `ShoppingCartService.cs`:

```csharp
public class ShoppingCartService
{
    // PROBLEM: Tight coupling!
    private ProductService _productService = new ProductService();
    private DiscountService _discountService = new DiscountService();
    private LoggingService _loggingService = new LoggingService();

    private List<CartItem> _items = new List<CartItem>();

    public void AddItem(int productId, int quantity)
    {
        var product = _productService.GetProduct(productId);
        if (product == null)
            throw new ArgumentException("Product not found");

        if (product.StockQuantity < quantity)
            throw new InvalidOperationException("Not enough stock");

        _items.Add(new CartItem
        {
            ProductId = productId,
            ProductName = product.Name,
            UnitPrice = product.Price,
            Quantity = quantity
        });

        _loggingService.Log($"Added {quantity}x {product.Name} to cart");
    }

    public decimal CalculateTotal(string discountCode = null)
    {
        decimal subtotal = _items.Sum(i => i.UnitPrice * i.Quantity);

        if (!string.IsNullOrEmpty(discountCode))
        {
            var discount = _discountService.GetDiscount(discountCode);
            if (discount != null)
            {
                subtotal -= subtotal * (discount.Percentage / 100m);
            }
        }

        return subtotal;
    }

    // ... other methods
}
```

### Task 4.2: Refactor the code

Create the following interfaces and refactor `ShoppingCartService`:

1. **Create interface `IProductService`:**

   ```csharp
   public interface IProductService
   {
       Product GetProduct(int productId);
       bool IsInStock(int productId, int quantity);
   }
   ```

2. **Create interface `IDiscountService`:**

   ```csharp
   public interface IDiscountService
   {
       Discount GetDiscount(string code);
       bool IsValidCode(string code);
   }
   ```

3. **Create interface `ILogger`:**

   ```csharp
   public interface ILogger
   {
       void Log(string message);
       void LogError(string message, Exception ex);
   }
   ```

4. **Refactor `ShoppingCartService`:**
   - Change dependencies to interfaces
   - Add a constructor that receives dependencies
   - Do not change the method logic!

### Task 4.3: Create a test project

1. Create a new xUnit test project: `ShoppingCart.Tests`
2. Add a reference to the `ShoppingCart` project
3. Install Moq: `dotnet add package Moq`

### Task 4.4: Write tests

Write at least **10 tests** for the following scenarios:

**For AddItem:**

- [ ] Product exists and stock is sufficient → added to cart
- [ ] Product not found → throws `ArgumentException`
- [ ] Not enough stock → throws `InvalidOperationException`
- [ ] Verify that `Log` is called

**For CalculateTotal:**

- [ ] Empty cart → returns 0
- [ ] Cart without discount → returns correct sum
- [ ] Cart with discount code → applies discount
- [ ] Invalid discount code → no discount

**For RemoveItem:**

- [ ] Removes an existing product
- [ ] Attempts to remove a product that doesn't exist → appropriate handling

**For ClearCart:**

- [ ] Clears the cart

### Task 4.5: Run the tests

```bash
cd ShoppingCart.Tests
dotnet test
```

**Goal:** At least 10 passing tests!

---

## PART 5: Theory

### Task 5.1: Answer the theory questions

Open [Questions.md](Questions.md) and answer the questions directly in that file. Write your answers in the `ANSWER:` sections.

---

## Running Tests

**All tests:**

```bash
dotnet test
```

**Only a specific project:**

```bash
dotnet test OrderSystem.Refactored.Tests
```

**Verbose mode (shows test names):**

```bash
dotnet test --logger "console;verbosity=detailed"
```

---

## Submission

Submit the entire `UnitTestingObjects` folder (zipped).

**Make sure that:**

- [ ] All tests pass: `dotnet test`
- [ ] At least 8 OrderService tests
- [ ] ShoppingCart is refactored
- [ ] At least 10 ShoppingCart tests
- [ ] Theory questions answered (`Questions.md`)

---

## Grading Criteria

### Pass

- [ ] PART 1-3 completed
- [ ] At least 8 tests for OrderService
- [ ] Tests pass

### Good

- [ ] All of the above +
- [ ] PART 4 started (ShoppingCart refactored)
- [ ] At least 15 tests in total
- [ ] Theory questions answered

### Excellent

- [ ] All parts completed
- [ ] At least 25 tests in total
- [ ] `[Theory]` and `[InlineData]` used
- [ ] Code is clean and well documented
- [ ] Excellent answers to theory questions

---

## Useful Links

### Wiki materials

- [Unit Testing - Theory](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/eng/04-Advanced/UnitTesting/Unit-Testing.md)
- [Mocking examples](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/eng/04-Advanced/UnitTesting/Unit-Testing-Examples.md)
- [Dependency Injection](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/eng/04-Advanced/Dependency-Injection.md) - DI and DIP
- [Interfaces](https://github.com/xamk-mire/Xamk-wiki/blob/main/C%23/eng/02-OOP-Concepts/Interfaces.md)
- [SOLID principles](https://github.com/xamk-mire/Xamk-wiki/blob/main/Programming-guidelines/SOLID.md)

### External resources

- [Moq documentation](https://github.com/moq/moq4)
- [Moq Quickstart](https://github.com/moq/moq4/wiki/Quickstart)
- [Microsoft: Dependency Injection](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)

---

## Support and Questions

If you need help:

1. Check the wiki materials
2. See Moq documentation
3. Ask classmates or the instructor

---
