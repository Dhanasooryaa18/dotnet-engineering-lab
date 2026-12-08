namespace EngineeringLab.Api.Services;

public interface IOrderRepository
{
    string GetStatus(int orderId);
}