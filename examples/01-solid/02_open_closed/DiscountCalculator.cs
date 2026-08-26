namespace SolidExamples.OpenClosed;

// ==========================================
// ❌ BAD: Modifying calculator on every new discount rule
// ==========================================
public enum CustomerTier { Regular, Premium, Vip, Employee }

public class BadDiscountCalculator
{
    public decimal Calculate(decimal total, CustomerTier tier)
    {
        // Violates OCP: Any new tier requires modifying this switch statement
        return tier switch
        {
            CustomerTier.Regular => total * 0.05m,
            CustomerTier.Premium => total * 0.15m,
            CustomerTier.Vip => total * 0.30m,
            CustomerTier.Employee => total * 0.50m,
            _ => 0m
        };
    }
}

// ==========================================
// ✅ GOOD: Strategy pattern enables extension without modification
// ==========================================

public record CustomerContext(string Tier, int CompletedOrdersCount);

public interface IDiscountStrategy
{
    bool IsApplicable(CustomerContext context);
    decimal CalculateDiscount(decimal totalAmount);
}

public class RegularDiscountStrategy : IDiscountStrategy
{
    public bool IsApplicable(CustomerContext context) => context.Tier == "Regular";
    public decimal CalculateDiscount(decimal totalAmount) => totalAmount * 0.05m;
}

public class PremiumDiscountStrategy : IDiscountStrategy
{
    public bool IsApplicable(CustomerContext context) => context.Tier == "Premium";
    public decimal CalculateDiscount(decimal totalAmount) => totalAmount * 0.15m;
}

public class VipDiscountStrategy : IDiscountStrategy
{
    public bool IsApplicable(CustomerContext context) => context.Tier == "VIP";
    public decimal CalculateDiscount(decimal totalAmount) => totalAmount * 0.30m;
}

// NEW RULE: Adding loyalty discount without touching existing classes!
public class LoyaltyDiscountStrategy : IDiscountStrategy
{
    public bool IsApplicable(CustomerContext context) => context.CompletedOrdersCount >= 20;
    public decimal CalculateDiscount(decimal totalAmount) => totalAmount * 0.25m;
}

// Closed for modification, open for extension
public class DiscountService
{
    private readonly IEnumerable<IDiscountStrategy> _strategies;

    public DiscountService(IEnumerable<IDiscountStrategy> strategies)
    {
        _strategies = strategies;
    }

    public decimal ApplyBestDiscount(decimal totalAmount, CustomerContext context)
    {
        var matchedDiscount = _strategies
            .Where(s => s.IsApplicable(context))
            .Select(s => s.CalculateDiscount(totalAmount))
            .DefaultIfEmpty(0m)
            .Max();

        return totalAmount - matchedDiscount;
    }
}
