using System.Net;
using System.Net.Http.Json;

namespace SimpleInventoryManagmentSystem.Tests;

public class IntegrationTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public IntegrationTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Should_Create_Product()
    {
        var product = new CreateProductRequest
        {
            Name = "Laptop",
            Description = "Gaming Laptop",
            Price = 1000,
            Stock = 10
        };

        var response = await _client.PostAsJsonAsync("/products", product);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(created);
        Assert.Equal("Laptop", created!.Name);
        Assert.Equal(10, created.Stock);
    }


    [Fact]
    public async Task Should_Return_Products()
    {
        var response = await _client.GetAsync("/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var products = await response.Content.ReadFromJsonAsync<List<Product>>();

        Assert.NotNull(products);
    }

    [Fact]
    public async Task Should_Create_Order_And_Decrease_Stock()
    {
        var product = new CreateProductRequest
        {
            Name = "Phone",
            Description = "Smartphone",
            Price = 500,
            Stock = 10
        };

        var prodResponse = await _client.PostAsJsonAsync("/products", product);
        var createdProduct = await prodResponse.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(createdProduct);

        var orderRequest = new CreateOrderRequest
        {
            CustomerId = 1,
            Items =
            [
                new CreateOrderItemRequest
                {
                    ProductId = createdProduct!.Id,
                    Quantity = 2
                }
            ]
        };

        var orderResponse = await _client.PostAsJsonAsync("/orders", orderRequest);

        Assert.Equal(HttpStatusCode.OK, orderResponse.StatusCode);

        var order = await orderResponse.Content.ReadFromJsonAsync<Order>();

        Assert.NotNull(order);
        Assert.Single(order!.Items);
        Assert.True(order.TotalAmount == 1150);
    }

    [Fact]
    public async Task Should_Fail_When_Stock_Is_Insufficient()
    {
        var product = new CreateProductRequest
        {
            Name = "Tablet",
            Description = "iPad",
            Price = 300,
            Stock = 1
        };

        var prodResponse = await _client.PostAsJsonAsync("/products", product);
        var createdProduct = await prodResponse.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(createdProduct);

        var orderRequest = new CreateOrderRequest
        {
            CustomerId = 1,
            Items =
            [
                new CreateOrderItemRequest
                {
                    ProductId = createdProduct!.Id,
                    Quantity = 999
                }
            ]
        };

        var orderResponse = await _client.PostAsJsonAsync("/orders", orderRequest);

        Assert.Equal(HttpStatusCode.BadRequest, orderResponse.StatusCode);
    }
}