# Testing Objects - Theory Questions

Answer the questions directly in this file. Write your answers in the `ANSWER:` sections.

---

## 1. Tight Coupling

### 1.1 What is tight coupling?
Explain in your own words: What does "tight coupling" mean in object-oriented programming?

**ANSWER:**


### 1.2 Why is tight coupling a problem in testing?
Run the tests with `dotnet test OrderSystem.Tests` and see what happens.
Give at least 3 reasons why tightly coupled code is hard to test.

**ANSWER:**


### 1.3 Example of the problem
Look at `OrderSystem/Services/OrderService.cs`. Which lines cause the tight coupling problem?

**ANSWER:**


---

## 2. Interfaces

### 2.1 What is an interface?
Briefly explain: What is an interface in C# and what is its purpose?

**ANSWER:**


### 2.2 How does an interface solve the testing problem?
Explain how an interface enables mocking. Why is it harder to mock a concrete class than an interface?

**ANSWER:**


### 2.3 Interface vs class
What is the difference between these two lines in terms of testability?
```csharp
// Option A
private PaymentService _paymentService;

// Option B
private IPaymentService _paymentService;
```

**ANSWER:**


---

## 3. Dependency Injection

### 3.1 What is Dependency Injection?
Explain in your own words: What does "Dependency Injection" mean?

**ANSWER:**


### 3.2 Constructor Injection
Why should dependencies be provided via the constructor instead of being created with `new` inside a method?

**ANSWER:**


### 3.3 Identify the difference
Compare these two approaches. Which is better for testability and why?

```csharp
// Approach A
public class OrderService
{
    private PaymentService _payment = new PaymentService();
}

// Approach B
public class OrderService
{
    private readonly IPaymentService _payment;
    
    public OrderService(IPaymentService payment)
    {
        _payment = payment;
    }
}
```

**ANSWER:**


---

## 4. Mocking

### 4.1 What is a mock?
Explain in your own words: What is a mock object and what is it used for?

**ANSWER:**


### 4.2 When to mock?
Give 3 examples of things that should be mocked in tests. Why those?

**ANSWER:**


### 4.3 When NOT to mock?
Give 2 examples of things you should NOT mock. Why?

**ANSWER:**


---

## 5. Moq Library

### 5.1 Setup vs Verify
Explain the difference between:
- `mock.Setup(x => x.Method()).Returns(value)`
- `mock.Verify(x => x.Method(), Times.Once)`

When would you use each?

**ANSWER:**


### 5.2 It.IsAny<T>()
What does `It.IsAny<int>()` do and when would you use it?

**ANSWER:**


### 5.3 Times class
Explain what these do:
- `Times.Once`
- `Times.Never`
- `Times.Exactly(3)`

**ANSWER:**


---

## 6. Practical analysis

### 6.1 Analyze the code
Look at this code and answer the questions:

```csharp
public class ReportService
{
    private DatabaseService _db = new DatabaseService();
    private EmailService _email = new EmailService();
    
    public void GenerateAndSendReport(int userId)
    {
        var data = _db.GetUserData(userId);
        var report = CreateReport(data);
        _email.SendEmail(userId, report);
    }
}
```

a) What are the testability problems in this code?

**ANSWER:**


b) How would you refactor this code to be testable? (Which interfaces would you create and how would you change the constructor?)

**ANSWER:**


---

## Submission

When you have answered all questions:
1. Save this file
2. Submit it as part of the assignment package
