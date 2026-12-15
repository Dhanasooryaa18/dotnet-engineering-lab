using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace EngineeringLab.Api.Tests;

public class OrderApiIntegrationTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OrderApiIntegrationTests(
        WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetOrder_ReturnsSuccessfulResponse()
    {
        // Act
        var response = await _client.GetAsync("/orders/101");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<OrderResponse>();

        Assert.NotNull(result);
        Assert.Equal(101, result.OrderId);
        Assert.Equal("Order 101 is Processing", result.Status);
    }

    private record OrderResponse(int OrderId, string Status);
}