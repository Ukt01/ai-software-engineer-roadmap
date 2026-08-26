namespace SolidExamples.SingleResponsibility;

// ==========================================
// ❌ BAD: God Object violating SRP
// ==========================================
public class BadOrderService
{
    public void ProcessOrder(string customerEmail, decimal amount)
    {
        // 1. Validation logic
        if (amount <= 0)
            throw new ArgumentException("Amount must be positive", nameof(amount));

        // 2. Database saving logic
        Console.WriteLine($"[DB] Saving order for {customerEmail} with total ${amount}");

        // 3. Invoice generation logic
        var invoice = $"INVOICE: ${amount} for {customerEmail}";

        // 4. Email notification logic
        Console.WriteLine($"[EMAIL] Sending invoice '{invoice}' to {customerEmail}");
    }
}

// ==========================================
// ✅ GOOD: Segregated single-purpose components
// ==========================================

public record Order(Guid Id, string CustomerEmail, decimal TotalAmount)
{
    public void Validate()
    {
        if (TotalAmount <= 0)
            throw new InvalidOperationException("Order total amount must be positive.");
    }
}

public interface IOrderRepository
{
    Task SaveAsync(Order order, CancellationToken ct = default);
}

public interface IInvoiceGenerator
{
    string GenerateInvoice(Order order);
}

public interface INotificationService
{
    Task SendInvoiceEmailAsync(string email, string invoice, CancellationToken ct = default);
}

// Orchestrator: Only coordinates the flow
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
        var invoice = _invoiceGenerator.GenerateInvoice(order);
        await _notificationService.SendInvoiceEmailAsync(order.CustomerEmail, invoice, ct);
    }
}
