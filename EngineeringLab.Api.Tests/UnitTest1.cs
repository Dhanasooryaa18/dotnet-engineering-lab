using EngineeringLab.Api.Services;
using Moq;

namespace EngineeringLab.Api.Tests;

public class OrderServiceTests
{
    [Fact]
    public void GetOrderStatus_ReturnsStatusFromRepository()
    {
        // Arrange
        var repositoryMock = new Mock<IOrderRepository>();

        repositoryMock
            .Setup(repository => repository.GetStatus(101))
            .Returns("Order 101 is Shipped");

        var orderService = new OrderService(repositoryMock.Object);

        // Act
        var result = orderService.GetOrderStatus(101);

        // Assert
        Assert.Equal("Order 101 is Shipped", result);

        repositoryMock.Verify(
            repository => repository.GetStatus(101),
            Times.Once
        );
    }
}