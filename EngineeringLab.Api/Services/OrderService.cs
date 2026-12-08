namespace EngineeringLab.Api.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public string GetOrderStatus(int orderId)
    {
        return _repository.GetStatus(orderId);
    }
}