namespace EngineeringLab.Api.Services;

public interface IOrderService
{
    string GetOrderStatus(int orderId);
}