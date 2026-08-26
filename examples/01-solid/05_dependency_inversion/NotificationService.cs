namespace SolidExamples.DependencyInversion;

// ==========================================
// ❌ BAD: High-level class tightly coupled to low-level details
// ==========================================

public class BadSendGridEmailService
{
    public void Send(string to, string body) => Console.WriteLine($"SendGrid sending to {to}");
}

public class BadUserRegistrationCoordinator
{
    // Concrete dependency instantiated directly
    private readonly BadSendGridEmailService _emailService = new BadSendGridEmailService();

    public void RegisterUser(string email)
    {
        // ... save user ...
        _emailService.Send(email, "Welcome to the platform!");
    }
}

// ==========================================
// ✅ GOOD: High-level & low-level depend on abstractions
// ==========================================

public record User(Guid Id, string Email, string FullName);

public interface IUserRepository
{
    Task AddAsync(User user, CancellationToken ct = default);
}

public interface IMessageSender
{
    Task SendWelcomeMessageAsync(string recipientEmail, string name, CancellationToken ct = default);
}

// Low-level Detail 1: SendGrid Email
public class SendGridMessageSender : IMessageSender
{
    public Task SendWelcomeMessageAsync(string recipientEmail, string name, CancellationToken ct = default)
    {
        Console.WriteLine($"[SENDGRID] Welcome email sent to {recipientEmail}");
        return Task.CompletedTask;
    }
}

// Low-level Detail 2: AWS SES Alternative (Can swap seamlessly)
public class AwsSesMessageSender : IMessageSender
{
    public Task SendWelcomeMessageAsync(string recipientEmail, string name, CancellationToken ct = default)
    {
        Console.WriteLine($"[AWS-SES] Welcome email sent to {recipientEmail}");
        return Task.CompletedTask;
    }
}

// High-level Domain Service: completely decoupled from email vendor or database technology
public class UserRegistrationService
{
    private readonly IUserRepository _repository;
    private readonly IMessageSender _messageSender;

    public UserRegistrationService(IUserRepository repository, IMessageSender messageSender)
    {
        _repository = repository;
        _messageSender = messageSender;
    }

    public async Task<User> RegisterAsync(string email, string fullName, CancellationToken ct = default)
    {
        var user = new User(Guid.NewGuid(), email, fullName);

        await _repository.AddAsync(user, ct);
        await _messageSender.SendWelcomeMessageAsync(user.Email, user.FullName, ct);

        return user;
    }
}
