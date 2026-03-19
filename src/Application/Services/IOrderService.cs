namespace ECommerceAPI.Application.Services;

using ECommerceAPI.Application.DTOs.Orders;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(Guid userId, CreateOrderRequest request, CancellationToken ct = default);
    Task<IEnumerable<OrderDto>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default);
}