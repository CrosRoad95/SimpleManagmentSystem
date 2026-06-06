namespace SimpleInventoryManagmentSystem.Tests;

public class UnitTests
{
    private readonly Customer _customer = new Customer
    {
        Name = "John",
        Location = "Poland"
    };

    public UnitTests()
    {

    }

    [InlineData(1, 0)]
    [InlineData(4, 0)]
    [InlineData(5, 10)]
    [InlineData(9, 10)]
    [InlineData(10, 20)]
    [InlineData(49, 20)]
    [InlineData(50, 30)]
    [InlineData(500, 30)]
    [Theory]
    public void VolumeDiscountTest(int amount, decimal expectedDiscount)
    {
        var ctx = new CalculationContext(new Order
        {
            Items =
            [
                new OrderItem
                {
                    Quantity = amount,
                }
            ]
        }, _customer, 100, DateTime.UtcNow);

        var result = new VolumeDiscount().Calculate(ctx);

        Assert.Equal(expectedDiscount, result);
    }

    [Fact]
    public void Europe_Should_Add_15Percent()
    {
        var order = new Order
        {
            Items =
            [
                new OrderItem
                {
                    Quantity = 1,
                    UnitPrice = 100,
                    TotalPrice = 100
                }
            ]
        };

        var calculator = new DiscountCalculator();

        var result = calculator.Calculate(order, new Customer { Location = "europe" }, new DateTime(2024, 6, 10));

        Assert.Equal(115m, result);
    }

    [Fact]
    public void VolumeDiscount_Should_Apply_20Percent()
    {
        var order = new Order
        {
            Items =
            [
                new OrderItem
                {
                    Quantity = 10,
                    UnitPrice = 10,
                    TotalPrice = 100
                }
            ]
        };

        var calculator = new DiscountCalculator();

        var result = calculator.Calculate(order, new Customer { Location = "us" }, new DateTime(2024, 6, 10));

        Assert.Equal(80m, result);
    }

    [Fact]
    public void HolidayDiscount_Should_Apply_In_December()
    {
        var order = new Order
        {
            Items =
            [
                new OrderItem
                {
                    Quantity = 2,
                    UnitPrice = 100,
                    TotalPrice = 200
                }
            ]
        };

        var calculator = new DiscountCalculator();

        var result = calculator.Calculate(order, new Customer { Location = "us" }, new DateTime(2024, 12, 10));

        // base 200
        // no location
        // holiday: 15% of most expensive (200 * 0.15 = 30)
        // final = 170
        Assert.Equal(170m, result);
    }

    [Fact]
    public void HolidayDiscount_Should_Not_Apply_Outside_December()
    {
        var order = new Order
        {
            Items =
            [
                new OrderItem
                {
                    Quantity = 2,
                    UnitPrice = 100,
                    TotalPrice = 200
                }
            ]
        };

        var calculator = new DiscountCalculator();

        var result = calculator.Calculate(order, new Customer { Location = "us" }, new DateTime(2024, 6, 10));

        Assert.Equal(200m, result);
    }

    [Fact]
    public void BlackFriday_Should_Apply_When_Last_Friday()
    {
        var order = new Order
        {
            Items =
            [
                new OrderItem
                {
                    Quantity = 1,
                    UnitPrice = 100,
                    TotalPrice = 100
                }
            ]
        };

        var calculator = new DiscountCalculator();

        var blackFriday = new DateTime(2024, 11, 29);

        var result = calculator.Calculate(order, new Customer { Location = "us" }, blackFriday);

        // base 100
        // 25% discount = 75
        Assert.Equal(75m, result);
    }
}
