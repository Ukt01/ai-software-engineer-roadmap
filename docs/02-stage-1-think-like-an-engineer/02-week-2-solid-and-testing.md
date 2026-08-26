# Stage 1 — Week 2: SOLID Principles & Unit Testing

Welcome to Week 2 of Stage 1!

Writing readable single functions is step one. Step two is structuring classes, interfaces, and modules so software stays maintainable when requirements change.

This guide explores the **SOLID principles** and **Unit Testing with the AAA Pattern** using real-world **C# (.NET 8/9)** examples.

---

## Table of Contents
1. [Why SOLID Matters in Production](#1-why-solid-matters-in-production)
2. [Single Responsibility Principle (SRP)](#2-single-responsibility-principle-srp)
3. [Open / Closed Principle (OCP)](#3-open--closed-principle-ocp)
4. [Liskov Substitution Principle (LSP)](#4-liskov-substitution-principle-lsp)
5. [Interface Segregation Principle (ISP)](#5-interface-segregation-principle-isp)
6. [Dependency Inversion Principle (DIP)](#6-dependency-inversion-principle-dip)
7. [Unit Testing: AAA Pattern & Test Doubles](#7-unit-testing-aaa-pattern--test-doubles)
8. [Summary & Quick Reference Cheat Sheet](#8-summary--quick-reference-cheat-sheet)
9. [Week 2 Hands-On Action Items](#9-week-2-hands-on-action-items)

---

## 1. Why SOLID Matters in Production

Software rot happens when code is:
- **Rigid:** One small change breaks five unrelated modules.
- **Fragile:** Bugs appear in places you didn't touch.
- **Immobile:** Code cannot be reused because it is tightly coupled to concrete dependencies.

The 5 SOLID principles provide rules to prevent software rot:

| Acronym | Principle | Core Question |
| :--- | :--- | :--- |
| **S** | **Single Responsibility** | *Does this class have only one reason to change?* |
| **O** | **Open / Closed** | *Can I add features without editing existing tested code?* |
| **L** | **Liskov Substitution** | *Can I swap subclasses without breaking behavior?* |
| **I** | **Interface Segregation** | *Are clients forced to implement methods they don't use?* |
| **D** | **Dependency Inversion** | *Do high-level modules depend on abstractions or concrete classes?* |

---

## 2. Single Responsibility Principle (SRP)

> **"A class should have one, and only one, reason to change."** — Robert C. Martin

### The Code Smell
A single class handles business validation, database persistence, invoice generation, and email sending (God Object / Swiss Army Knife).

### ❌ Bad Example (Violation)
```csharp
public class OrderService
{
    public void ProcessOrder(Order order)
    {
        // 1. Business logic / validation
        if (order.TotalAmount <= 0)
            throw new InvalidOperationException("Invalid order amount");

        // 2. Database persistence
        using var connection = new SqlConnection("Server=...;Database=Orders;");
        connection.Open();
        var command = new SqlCommand("INSERT INTO Orders ...", connection);
        command.ExecuteNonQuery();

        // 3. Invoice generation
        var invoicePdf = GeneratePdfInvoice(order);

        // 4. Notification sending
        using var smtpClient = new SmtpClient("smtp.mailserver.com");
        smtpClient.Send(new MailMessage("orders@store.com", order.CustomerEmail, "Invoice", invoicePdf));
    }

    private byte[] GeneratePdfInvoice(Order order) => new byte[0];
}
```

### ✅ Good Example (Refactored)
Break concerns into dedicated, single-purpose classes orchestrated by a coordinator or domain service:

```csharp
// 1. Domain Entity & Business Validation
public class Order
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public decimal TotalAmount { get; init; }
    public string CustomerEmail { get; init; } = string.Empty;

    public void Validate()
    {
        if (TotalAmount <= 0)
            throw new DomainValidationException("Total amount must be greater than zero.");
    }
}

// 2. Persistence abstraction & implementation
public interface IOrderRepository
{
    Task SaveAsync(Order order, CancellationToken ct = default);
}

// 3. Invoice generation abstraction
public interface IInvoiceGenerator
{
    byte[] Generate(Order order);
}

// 4. Notification abstraction
public interface INotificationService
{
    Task SendInvoiceEmailAsync(string recipientEmail, byte[] invoiceData, CancellationToken ct = default);
}

// 5. Clean Orchestrator Service
public class OrderProcessor
{
    private readonly IOrderRepository _repository;
    private readonly IInvoiceGenerator _invoiceGenerator;
    private readonly INotificationService _notificationService;

    public OrderProcessor(
        IOrderRepository repository,
        IInvoiceGenerator invoiceGenerator,
        INotificationService notificationService)
    {
        _repository = repository;
        _invoiceGenerator = invoiceGenerator;
        _notificationService = notificationService;
    }

    public async Task ProcessAsync(Order order, CancellationToken ct = default)
    {
        order.Validate();

        await _repository.SaveAsync(order, ct);
        var invoice = _invoiceGenerator.Generate(order);
        await _notificationService.SendInvoiceEmailAsync(order.CustomerEmail, invoice, ct);
    }
}
```

---

## 3. Open / Closed Principle (OCP)

> **"Software entities should be open for extension, but closed for modification."**

### The Code Smell
Massive `switch` or `if/else if` statements checking type names or enum values to execute different algorithms. Every new type forces modifying the existing method, risking regressions.

### ❌ Bad Example (Violation)
```csharp
public enum CustomerType { Regular, Premium, Vip }

public class DiscountCalculator
{
    public decimal CalculateDiscount(decimal amount, CustomerType customerType)
    {
        // Adding a new customer type (e.g., Enterprise) modifies this method!
        return customerType switch
        {
            CustomerType.Regular => amount * 0.05m,
            CustomerType.Premium => amount * 0.15m,
            CustomerType.Vip => amount * 0.30m,
            _ => 0m
        };
    }
}
```

### ✅ Good Example (Refactored via Strategy Pattern)
Create a strategy interface. New rules are added as new classes without modifying existing logic:

```csharp
public interface IDiscountStrategy
{
    bool IsApplicable(CustomerContext context);
    decimal ApplyDiscount(decimal totalAmount);
}

public class RegularCustomerDiscount : IDiscountStrategy
{
    public bool IsApplicable(CustomerContext context) => context.Tier == "Regular";
    public decimal ApplyDiscount(decimal totalAmount) => totalAmount * 0.05m;
}

public class VipCustomerDiscount : IDiscountStrategy
{
    public bool IsApplicable(CustomerContext context) => context.Tier == "VIP";
    public decimal ApplyDiscount(decimal totalAmount) => totalAmount * 0.30m;
}

// Open for extension: Add EnterpriseCustomerDiscount without changing existing code!
public class EnterpriseCustomerDiscount : IDiscountStrategy
{
    public bool IsApplicable(CustomerContext context) => context.Tier == "Enterprise";
    public decimal ApplyDiscount(decimal totalAmount) => totalAmount * 0.40m;
}

// Calculator is closed for modification
public class DiscountService
{
    private readonly IEnumerable<IDiscountStrategy> _strategies;

    public DiscountService(IEnumerable<IDiscountStrategy> strategies)
    {
        _strategies = strategies;
    }

    public decimal Calculate(decimal amount, CustomerContext context)
    {
        var strategy = _strategies.FirstOrDefault(s => s.IsApplicable(context));
        return strategy?.ApplyDiscount(amount) ?? 0m;
    }
}
```

---

## 4. Liskov Substitution Principle (LSP)

> **"Functions that use pointers or references to base classes must be able to use objects of derived classes without knowing it."** — Barbara Liskov

### The Code Smell
Subclasses that override base methods by throwing `NotImplementedException`, returning unexpected nulls, or violating invariants/preconditions assumed by the caller.

### ❌ Bad Example (Classic Square/Rectangle or Read-Only File Violation)
```csharp
public class SqlFile
{
    public virtual string ReadText() => "SELECT * FROM Users";
    public virtual void WriteText(string text) => File.WriteAllText("query.sql", text);
}

public class ReadOnlySqlFile : SqlFile
{
    public override void WriteText(string text)
    {
        // Violates LSP: Callers expecting a SqlFile will crash at runtime!
        throw new InvalidOperationException("Cannot write to a read-only file.");
    }
}
```

### ✅ Good Example (Segregate Capabilities)
Refactor hierarchy so base contracts accurately represent real behavior:

```csharp
public interface IReadableStorage
{
    Task<string> ReadTextAsync(string path, CancellationToken ct = default);
}

public interface IWritableStorage : IReadableStorage
{
    Task WriteTextAsync(string path, string content, CancellationToken ct = default);
}

public class ReadOnlyDocumentStore : IReadableStorage
{
    public Task<string> ReadTextAsync(string path, CancellationToken ct = default)
    {
        return Task.FromResult("SELECT * FROM Logs");
    }
}

public class ReadWriteDocumentStore : IWritableStorage
{
    public Task<string> ReadTextAsync(string path, CancellationToken ct = default)
    {
        return Task.FromResult("SELECT * FROM Orders");
    }

    public Task WriteTextAsync(string path, string content, CancellationToken ct = default)
    {
        // Safe write execution
        return Task.CompletedTask;
    }
}
```

---

## 5. Interface Segregation Principle (ISP)

> **"Clients should not be forced to depend upon interfaces that they do not use."**

### The Code Smell
"Fat" interfaces with dozens of methods. Implementers end up writing dummy implementations or throwing `NotSupportedException`.

### ❌ Bad Example (Fat Interface)
```csharp
public interface IMultiFunctionDevice
{
    void Print(Document doc);
    void Scan(Document doc);
    void Fax(Document doc);
    void Staple(Document doc);
}

public class BasicDeskPrinter : IMultiFunctionDevice
{
    public void Print(Document doc) => Console.WriteLine("Printing...");

    // Forcing unnecessary methods on a simple printer:
    public void Scan(Document doc) => throw new NotSupportedException();
    public void Fax(Document doc) => throw new NotSupportedException();
    public void Staple(Document doc) => throw new NotSupportedException();
}
```

### ✅ Good Example (Lean, Role-Specific Interfaces)
```csharp
public interface IPrinter
{
    void Print(Document doc);
}

public interface IScanner
{
    void Scan(Document doc);
}

public interface IFaxMachine
{
    void Fax(Document doc);
}

// Simple printer only takes what it can do
public class BasicDeskPrinter : IPrinter
{
    public void Print(Document doc) => Console.WriteLine("Printing standard doc...");
}

// Enterprise printer implements combined interfaces
public class EnterpriseOfficePrinter : IPrinter, IScanner, IFaxMachine
{
    public void Print(Document doc) => Console.WriteLine("Laser printing...");
    public void Scan(Document doc) => Console.WriteLine("High-res optical scanning...");
    public void Fax(Document doc) => Console.WriteLine("Sending secure fax...");
}
```

---

## 6. Dependency Inversion Principle (DIP)

> **"High-level modules should not depend on low-level modules. Both should depend on abstractions. Abstractions should not depend on details. Details should depend on abstractions."**

### The Code Smell
Directly calling `new SqlConnection()`, `new SendGridClient()`, or concrete utility classes inside core business logic, preventing unit testing and tight coupling.

### ❌ Bad Example (Tightly Coupled)
```csharp
public class OrderService
{
    // Directly creating low-level concrete classes
    private readonly SqlServerOrderRepository _repo = new SqlServerOrderRepository();
    private readonly TwilioSmsSender _sms = new TwilioSmsSender();

    public void CompleteOrder(Order order)
    {
        _repo.Save(order);
        _sms.SendSms(order.CustomerPhone, "Order completed!");
    }
}
```

### ✅ Good Example (Inversion via Interfaces & DI)
```csharp
// Abstractions in domain / application layer
public interface IOrderRepository
{
    Task SaveAsync(Order order, CancellationToken ct = default);
}

public interface IMessageSender
{
    Task SendMessageAsync(string recipient, string message, CancellationToken ct = default);
}

// High-level service depends solely on abstractions
public class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly IMessageSender _messageSender;

    public OrderService(IOrderRepository repository, IMessageSender messageSender)
    {
        _repository = repository;
        _messageSender = messageSender;
    }

    public async Task CompleteOrderAsync(Order order, CancellationToken ct = default)
    {
        await _repository.SaveAsync(order, ct);
        await _messageSender.SendMessageAsync(order.CustomerPhone, "Order completed!", ct);
    }
}
```

---

## 7. Unit Testing: AAA Pattern & Test Doubles

Unit testing validates isolated pieces of logic quickly and reliably.

### The AAA Pattern Structure
1. **Arrange:** Instantiate SUT (System Under Test), configure mocks/test data.
2. **Act:** Execute the target method.
3. **Assert:** Validate expected return values, state mutations, or interaction calls.

### Production Unit Test Example (C# with xUnit & Moq)

```csharp
using Moq;
using Xunit;

public class OrderProcessorTests
{
    [Fact]
    public async Task ProcessAsync_WhenOrderIsValid_SavesAndSendsNotification()
    {
        // 1. Arrange
        var mockRepo = new Mock<IOrderRepository>();
        var mockInvoice = new Mock<IInvoiceGenerator>();
        var mockNotifier = new Mock<INotificationService>();

        var testOrder = new Order 
        { 
            TotalAmount = 250.00m, 
            CustomerEmail = "customer@example.com" 
        };
        var fakePdfBytes = new byte[] { 0x25, 0x50, 0x44, 0x46 };

        mockInvoice
            .Setup(i => i.Generate(testOrder))
            .Returns(fakePdfBytes);

        var sut = new OrderProcessor(mockRepo.Object, mockInvoice.Object, mockNotifier.Object);

        // 2. Act
        await sut.ProcessAsync(testOrder);

        // 3. Assert
        mockRepo.Verify(r => r.SaveAsync(testOrder, It.IsAny<CancellationToken>()), Times.Once);
        mockInvoice.Verify(i => i.Generate(testOrder), Times.Once);
        mockNotifier.Verify(n => n.SendInvoiceEmailAsync("customer@example.com", fakePdfBytes, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ProcessAsync_WhenOrderAmountIsInvalid_ThrowsValidationException()
    {
        // Arrange
        var mockRepo = new Mock<IOrderRepository>();
        var mockInvoice = new Mock<IInvoiceGenerator>();
        var mockNotifier = new Mock<INotificationService>();

        var invalidOrder = new Order { TotalAmount = -50m, CustomerEmail = "bad@test.com" };
        var sut = new OrderProcessor(mockRepo.Object, mockInvoice.Object, mockNotifier.Object);

        // Act & Assert
        await Assert.ThrowsAsync<DomainValidationException>(() => sut.ProcessAsync(invalidOrder));
        mockRepo.Verify(r => r.SaveAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
```

### Alternative C# Test Example (Using NSubstitute & FluentAssertions)

```csharp
using FluentAssertions;
using NSubstitute;
using Xunit;

public class OrderProcessorNSubstituteTests
{
    private readonly IOrderRepository _repository = Substitute.For<IOrderRepository>();
    private readonly IInvoiceGenerator _invoiceGenerator = Substitute.For<IInvoiceGenerator>();
    private readonly INotificationService _notificationService = Substitute.For<INotificationService>();
    private readonly OrderProcessor _sut;

    public OrderProcessorNSubstituteTests()
    {
        _sut = new OrderProcessor(_repository, _invoiceGenerator, _notificationService);
    }

    [Fact]
    public async Task ProcessAsync_ValidOrder_ExecutesWorkflowSuccessfully()
    {
        // Arrange
        var order = new Order(Guid.NewGuid(), "dev@example.com", 150.00m);
        var expectedInvoice = "INVOICE #1001";
        _invoiceGenerator.GenerateInvoice(order).Returns(expectedInvoice);

        // Act
        Func<Task> act = async () => await _sut.ProcessAsync(order);

        // Assert
        await act.Should().NotThrowAsync();
        await _repository.Received(1).SaveAsync(order, Arg.Any<CancellationToken>());
        _invoiceGenerator.Received(1).GenerateInvoice(order);
        await _notificationService.Received(1).SendInvoiceEmailAsync(order.CustomerEmail, expectedInvoice, Arg.Any<CancellationToken>());
    }
}
```

---

## 8. Summary & Quick Reference Cheat Sheet

```
+-------------------------------------------------------------------------------+
|                               SOLID PRINCIPLES (C#)                           |
+---+-----------------------------+---------------------------------------------+
| S | Single Responsibility       | 1 class = 1 reason to change.               |
| O | Open / Closed               | Extend via polymorphism, avoid editing core.|
| L | Liskov Substitution         | Subclasses must honor parent contracts.     |
| I | Interface Segregation       | Small, focused interfaces > fat interfaces. |
| D | Dependency Inversion        | Depend on abstractions, inject details.     |
+---+-----------------------------+---------------------------------------------+
```

---

## 9. Week 2 Hands-On Action Items

- [ ] Check [`examples/01-solid`](../../examples/01-solid/) for full runnable C# (.NET 8/9) reference implementations.
- [ ] Inspect your existing code for "God Classes" and refactor to SRP.
- [ ] Replace a `switch` on type with Strategy Pattern (OCP).
- [ ] Write 3 unit tests using the AAA pattern and Mocking (Moq or NSubstitute) for external boundaries.
