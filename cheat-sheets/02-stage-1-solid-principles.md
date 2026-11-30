# Stage 1 Cheat Sheet — SOLID Principles & Clean Code

A high-density reference guide covering the 5 S.O.L.I.D. architectural principles, Clean Code heuristics, code smell detection, and unit testing patterns in modern **C# (.NET 8/9)**.

---

## 1. SOLID Principles At a Glance

| Letter | Principle Name | Core Heuristic | Real-World Analogy | Primary Code Smell |
| :--- | :--- | :--- | :--- | :--- |
| **S** | **Single Responsibility (SRP)** | One class = one reason to change | Swiss Army Knife vs. Chef Knife | God class, mixed business & I/O logic |
| **O** | **Open/Closed (OCP)** | Open for extension, closed for modification | Smartphone app store / plugins | Sprawling `switch` or `if/else` ladders |
| **L** | **Liskov Substitution (LSP)** | Subtypes must be substitutable for base types | Electric bulb socket (any bulb fits) | `throw new NotImplementedException()` |
| **I** | **Interface Segregation (ISP)** | Clients should not depend on unused interfaces | Dedicated remote buttons vs. 100-button monolith | Fat interfaces with empty/stub methods |
| **D** | **Dependency Inversion (DIP)** | Depend on abstractions, not concrete implementations | Wall electrical socket vs. hardwired cable | Direct `new Service()` instantiation |

---

## 2. Deep Dive: S.O.L.I.D. in Modern C#

### S — Single Responsibility Principle (SRP)
> *"A class should have one, and only one, reason to change."*

```csharp
// VIOLATION: Mixed user validation, DB persistence, and email dispatching
public class UserService
{
    public void RegisterUser(string email, string password)
    {
        if (!email.Contains('@')) throw new ArgumentException("Invalid email");
        
        // Direct DB persistence logic
        using var conn = new SqlConnection("Server=...;");
        conn.Execute("INSERT INTO Users...", new { email, password });

        // Direct email dispatch logic
        using var smtp = new SmtpClient();
        smtp.Send(new MailMessage("noreply@app.com", email, "Welcome", "Hello!"));
    }
}

// ADHERENCE: Separated into dedicated, focused components
public record UserRegistrationRequest(string Email, string Password);

public interface IUserRepository
{
    Task SaveAsync(UserRegistrationRequest user, CancellationToken ct = default);
}

public interface IEmailNotificationService
{
    Task SendWelcomeEmailAsync(string email, CancellationToken ct = default);
}

public class UserRegistrationHandler(
    IUserRepository repository, 
    IEmailNotificationService notificationService)
{
    public async Task RegisterAsync(UserRegistrationRequest request, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(request.Email);
        await repository.SaveAsync(request, ct);
        await notificationService.SendWelcomeEmailAsync(request.Email, ct);
    }
}
```

---

### O — Open/Closed Principle (OCP)
> *"Software entities should be open for extension, but closed for modification."*

```csharp
// VIOLATION: Adding new discount types requires modifying existing calculation code
public class DiscountCalculator
{
    public decimal Calculate(string customerType, decimal amount) => customerType switch
    {
        "Regular" => amount * 0.95m,
        "Premium" => amount * 0.85m,
        "VIP" => amount * 0.70m,
        _ => amount
    };
}

// ADHERENCE: Strategy Pattern extension without modifying calculator core
public interface IDiscountStrategy
{
    bool AppliesTo(CustomerProfile customer);
    decimal ApplyDiscount(decimal amount);
}

public sealed class VipDiscountStrategy : IDiscountStrategy
{
    public bool AppliesTo(CustomerProfile customer) => customer.IsVip;
    public decimal ApplyDiscount(decimal amount) => amount * 0.70m;
}

public class OrderPricingEngine(IEnumerable<IDiscountStrategy> strategies)
{
    public decimal CalculateFinalPrice(CustomerProfile customer, decimal amount)
    {
        var strategy = strategies.FirstOrDefault(s => s.AppliesTo(customer));
        return strategy is not null ? strategy.ApplyDiscount(amount) : amount;
    }
}
```

---

### L — Liskov Substitution Principle (LSP)
> *"Subtypes must be substitutable for their base types without altering system correctness."*

```csharp
// VIOLATION: Subclass breaks invariant / contract of base class
public class Rectangle
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }
    public int Area => Width * Height;
}

public class Square : Rectangle
{
    public override int Width { set => base.Width = base.Height = value; }
    public override int Height { set => base.Width = base.Height = value; }
}
// Calling code setting Width = 5, Height = 4 expects Area = 20, but gets 16.

// ADHERENCE: Model contracts through explicit interfaces
public interface IShape
{
    int CalculateArea();
}

public readonly record struct Rectangle(int Width, int Height) : IShape
{
    public int CalculateArea() => Width * Height;
}

public readonly record struct Square(int Side) : IShape
{
    public int CalculateArea() => Side * Side;
}
```

---

### I — Interface Segregation Principle (ISP)
> *"Clients should not be forced to depend on methods they do not use."*

```csharp
// VIOLATION: Fat monolithic interface
public interface IOrderProcessor
{
    void ValidatePayment();
    void ProcessPayment();
    void ShipGoods();
    void SendRefund();
    void GenerateTaxInvoice();
}

// ADHERENCE: Role-specific, composable interfaces
public interface IPaymentProcessor
{
    Task ProcessPaymentAsync(Guid orderId, decimal amount, CancellationToken ct = default);
}

public interface IRefundProcessor
{
    Task ProcessRefundAsync(Guid orderId, decimal amount, CancellationToken ct = default);
}

public interface IShippingService
{
    Task CreateShipmentAsync(Guid orderId, Address destination, CancellationToken ct = default);
}

// Consuming service injects only required capability
public sealed class CheckoutService(IPaymentProcessor paymentProcessor, IShippingService shippingService)
{
    public async Task CheckoutAsync(Order order, CancellationToken ct = default)
    {
        await paymentProcessor.ProcessPaymentAsync(order.Id, order.Total, ct);
        await shippingService.CreateShipmentAsync(order.Id, order.ShippingAddress, ct);
    }
}
```

---

### D — Dependency Inversion Principle (DIP)
> *"1. High-level modules should not depend on low-level modules. Both should depend on abstractions."*  
> *"2. Abstractions should not depend on details. Details should depend on abstractions."*

```csharp
// VIOLATION: High-level OrderService directly instantiates low-level SQL database
public class OrderService
{
    private readonly SqlServerOrderStore _store = new(); // Hard coupling
    
    public void PlaceOrder(Order order) => _store.Insert(order);
}

// ADHERENCE: Inverted dependency via contract abstraction & constructor injection
public interface IOrderStore
{
    Task SaveOrderAsync(Order order, CancellationToken ct = default);
}

public sealed class OrderService(IOrderStore store)
{
    public async Task PlaceOrderAsync(Order order, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(order);
        await store.SaveOrderAsync(order, ct);
    }
}

// ASP.NET Core DI Registration (.NET 8/9)
// builder.Services.AddScoped<IOrderStore, SqlServerOrderStore>();
// builder.Services.AddScoped<OrderService>();
```

---

## 3. Clean Code Heuristics & Rules

```
Clean Code Heuristics
├── Meaningful Naming
│   ├── Intention-revealing (`isAccountActive` vs `flag`)
│   ├── Pronounceable & Searchable (`MAX_RETRY_COUNT` vs `mrc`)
│   └── Avoid Disinformation (`userList` that is actually a `Dictionary`)
├── Functions & Methods
│   ├── Small & Single-Purpose (< 20 lines)
│   ├── Minimal Parameters (<= 3 arguments; use records/objects for more)
│   └── No Side Effects (Command-Query Separation / CQS)
└── Error Handling
    ├── Use Exceptions or Result<T> over magical return codes
    ├── Fail fast at method boundary with guard clauses
    └── Clean cleanup using `using` / `IAsyncDisposable`
```

### Guard Clauses Pattern (.NET 8/9)

```csharp
public sealed class OrderProcessor
{
    public void Process(Order? order, decimal discount)
    {
        // Fail-Fast Guards
        ArgumentNullException.ThrowIfNull(order);
        ArgumentOutOfRangeException.ThrowIfNegative(discount);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(discount, 100);

        // Core business logic proceeds cleanly without nested if blocks
        order.ApplyDiscountPercentage(discount);
    }
}
```

---

## 4. SOLID & Architecture Visual Map

```mermaid
flowchart TD
    subgraph Client / Controller
        CTRL[API Controller]
    end

    subgraph High-Level Domain [DIP / SRP]
        HANDLER[Order Registration Handler]
        IPAY[<< Interface >>\nIPaymentProcessor]
        ISTORE[<< Interface >>\nIOrderRepository]
    end

    subgraph Low-Level Infrastructure [OCP / ISP]
        STRIPE[StripePaymentService]
        SQL[SqlOrderRepository]
    end

    CTRL --> HANDLER
    HANDLER --> IPAY
    HANDLER --> ISTORE
    STRIPE -.->|Implements| IPAY
    SQL -.->|Implements| ISTORE

    classDef interface fill:#1e3a8a,stroke:#60a5fa,stroke-width:2px,color:#fff;
    classDef concrete fill:#1f2937,stroke:#3b82f6,stroke-width:1px,color:#fff;
    class IPAY,ISTORE interface;
    class CTRL,HANDLER,STRIPE,SQL concrete;
```

---

## 5. Unit Testing with SOLID (xUnit + NSubstitute + FluentAssertions)

```csharp
public class OrderServiceTests
{
    private readonly IOrderRepository _repository = Substitute.For<IOrderRepository>();
    private readonly IPaymentProcessor _paymentProcessor = Substitute.For<IPaymentProcessor>();
    private readonly OrderService _sut; // System Under Test

    public OrderServiceTests()
    {
        _sut = new OrderService(_repository, _paymentProcessor);
    }

    [Fact]
    public async Task PlaceOrderAsync_WhenValidOrder_SavesAndProcessesPayment()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), 150.00m);
        _paymentProcessor.ProcessPaymentAsync(order.Id, order.Total, Arg.Any<CancellationToken>())
            .Returns(Task.CompletedTask);

        // Act
        var act = () => _sut.PlaceOrderAsync(order);

        // Assert
        await act.Should().NotThrowAsync();
        await _repository.Received(1).SaveAsync(order, Arg.Any<CancellationToken>());
        await _paymentProcessor.Received(1).ProcessPaymentAsync(order.Id, 150.00m, Arg.Any<CancellationToken>());
    }
}
```
