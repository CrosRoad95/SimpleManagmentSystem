using Microsoft.EntityFrameworkCore;

namespace SimpleInventoryManagmentSystem;

public static class Endpoints
{
    public static WebApplication AddApi(this WebApplication app)
    {
        app.MapGet("/products", async (ApplicationDbContext db) =>
        {
            return await db.Products.ToListAsync();
        });

        app.MapPost("/products", async (ApplicationDbContext db, CreateProductRequest req) =>
        {
            if (string.IsNullOrWhiteSpace(req.Name) ||
                string.IsNullOrWhiteSpace(req.Description))
                return Results.BadRequest("Name and Description are required.");

            if (req.Name.Length > 50 || req.Description.Length > 50)
                return Results.BadRequest("Max length is 50.");

            var product = new Product
            {
                Name = req.Name,
                Description = req.Description,
                Price = req.Price,
                Stock = req.Stock
            };

            db.Products.Add(product);
            await db.SaveChangesAsync();

            return Results.Created($"/products/{product.Id}", product);
        });

        app.MapPost("/orders", async (ApplicationDbContext db, CreateOrderRequest req, DiscountCalculator discountCalculator) =>
        {
            var customer = await db.Customers
                .FirstOrDefaultAsync(x => x.Id == req.CustomerId);

            if (customer == null)
                return Results.NotFound("Customer not found.");

            var order = new Order
            {
                CustomerId = customer.Id,
                CreatedAt = DateTime.UtcNow,
                Items = new List<OrderItem>()
            };

            foreach (var item in req.Items)
            {
                var product = await db.Products
                    .FirstOrDefaultAsync(x => x.Id == item.ProductId);

                if (product == null)
                    return Results.BadRequest($"Product {item.ProductId} not found.");

                if (product.Stock < item.Quantity)
                    return Results.BadRequest($"Insufficient stock for {product.Name}");

                product.Stock -= item.Quantity;

                var lineTotal = product.Price * item.Quantity;

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    TotalPrice = lineTotal
                });
            }

            decimal total = discountCalculator.Calculate(order, customer, DateTime.UtcNow);

            order.TotalAmount = total;

            db.Orders.Add(order);

            await db.SaveChangesAsync();

            return Results.Ok(order);
        });

        return app;
    }
}

public class CreateProductRequest
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}

public class CreateOrderRequest
{
    public int CustomerId { get; set; }
    public List<CreateOrderItemRequest> Items { get; set; } = [];
}

public class CreateOrderItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
