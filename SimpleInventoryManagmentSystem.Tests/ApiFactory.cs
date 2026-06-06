using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SimpleInventoryManagmentSystem.Tests;

public class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        if (!Directory.Exists("dbs"))
            Directory.CreateDirectory("dbs");

        var dbPath = $"Data Source=./dbs/app_{Guid.NewGuid():N}.db";

        builder.ConfigureAppConfiguration(app =>
        {
            app.AddInMemoryCollection(new Dictionary<string, string>
            {
                ["ConnectionStrings:DefaultConnection"] = dbPath
            });
        });


        builder.ConfigureServices(services =>
        {
            var sp = services.BuildServiceProvider();

            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Ensure DB exists
            db.Database.EnsureCreated();

            // CLEAN STATE (important for tests)
            db.Customers.RemoveRange(db.Customers);
            db.Products.RemoveRange(db.Products);
            db.Orders.RemoveRange(db.Orders);
            db.SaveChanges();

            // SEED DEFAULT CUSTOMER
            db.Customers.Add(new Customer
            {
                Id = 1,
                Name = "Test Customer",
                Location = "europe"
            });

            db.SaveChanges();
        });
    }
}
