namespace EngineeringLab.Api.Services;

public class InMemoryOrderRepository : IOrderRepository
{
    public string GetStatus(int orderId)
    {
        return $"Order {orderId} is Processing";
    }
}