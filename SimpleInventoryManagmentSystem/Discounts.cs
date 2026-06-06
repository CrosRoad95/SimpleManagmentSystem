namespace SimpleInventoryManagmentSystem;

// This combination is used across multiple discount calculations.
// Encapsulating it in a single struct allows us to extend the context later
// (e.g. adding currency, region metadata, or campaign flags) without changing
// method signatures everywhere.
//
// We use a struct instead of a class to avoid unnecessary heap allocations,
// since this data is small, short-lived, and passed frequently during calculations.
public record struct CalculationContext(Order order, Customer Customer, decimal Total, DateTime now);

public abstract class Discount
{
    public abstract decimal Calculate(CalculationContext calculationContext);
}

public abstract class PricingRule
{
    public abstract decimal Calculate(CalculationContext calculationContext);
}

public class VolumeDiscount : Discount
{
    public override decimal Calculate(CalculationContext calculationContext)
    {
        var units = calculationContext.order.Items.Sum(x => x.Quantity);

        if (units >= 50)
            return calculationContext.Total * 0.30m;

        if (units >= 10)
            return calculationContext.Total * 0.20m;

        if (units >= 5)
            return calculationContext.Total * 0.10m;

        return 0m;
    }
}

public class LocationPricing : PricingRule
{
    public override decimal Calculate(CalculationContext calculationContext)
    {
        return calculationContext.Customer.Location.ToLower() switch
        {
            "europe" => calculationContext.Total * 0.15m,
            "asia" => calculationContext.Total * 0.05m,
            _ => 0m
        };
    }
}

public class BlackFridayDiscount : Discount
{
    public override decimal Calculate(CalculationContext calculationContext)
    {
        if (calculationContext.now.Month != 11)
            return 0m;

        var lastFriday = new DateTime(calculationContext.now.Year, 11, 30);
        while (lastFriday.DayOfWeek != DayOfWeek.Friday)
            lastFriday = lastFriday.AddDays(-1);

        return calculationContext.now.Date == lastFriday.Date ? calculationContext.Total * 0.25m : 0m;
    }
}

// Example of parametrized discount
public class HolidayDiscount : Discount
{
    private readonly decimal _discount;

    public HolidayDiscount(decimal discount = 0.15m)
    {
        _discount = discount;
    }

    public override decimal Calculate(CalculationContext calculationContext)
    {
        if (calculationContext.now.Month != 12)
            return 0m;

        var mostExpensive = calculationContext.order.Items
            .OrderByDescending(x => x.UnitPrice)
            .FirstOrDefault();

        if (mostExpensive == null)
            return 0m;

        var value = mostExpensive.UnitPrice * mostExpensive.Quantity;

        return value * _discount;
    }
}

public class DiscountCalculator
{
    // Can be inlined like this, or retrieved from IServiceProvider using `IEnumerable<Discount>` and `IEnumerable<PricingRule>`
    private readonly Discount[] _discounts = [
        new VolumeDiscount(),
        new BlackFridayDiscount(),
        new HolidayDiscount()
    ];

    private readonly PricingRule[] _pricingRules = [
        new LocationPricing()
    ];

    public decimal Calculate(Order order, Customer customer, DateTime now)
    {
        var baseTotal = order.Items.Sum(x => x.TotalPrice);

        var adjustedTotal = baseTotal + _pricingRules.Sum(x => x.Calculate(new(order, customer, baseTotal, now)));

        // pick BEST discount
        var bestDiscount = _discounts.Max(d => d.Calculate(new(order, customer, adjustedTotal, now)));

        return adjustedTotal - bestDiscount;
    }
}