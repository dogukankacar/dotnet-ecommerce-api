namespace ECommerceAPI.Application.DTOs.Orders;

public record OrderItemRequest(Guid ProductId, int Quantity);
public record CreateOrderRequest(List<OrderItemRequest> Items);

public record OrderItemDto(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice);
public record OrderDto(Guid Id, string Status, decimal TotalAmount, DateTime CreatedAt, List<OrderItemDto> Items);