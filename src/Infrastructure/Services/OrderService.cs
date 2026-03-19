using ECommerceAPI.Application.DTOs.Orders;
using ECommerceAPI.Application.Services;
using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Domain.Interfaces;
using ECommerceAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Infrastructure.Services;

public class OrderService(AppDbContext db) : IOrderService
{
    public async Task<OrderDto> CreateOrderAsync(Guid userId, CreateOrderRequest req, CancellationToken ct = default)
    {
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        try
        {
            var order = new Order { UserId = userId };
            decimal total = 0;

            foreach (var item in req.Items)
            {
                var product = await db.Products.FindAsync([item.ProductId], ct)
                    ?? throw new KeyNotFoundException($"Ürün bulunamadı: {item.ProductId}");

                if (product.Stock < item.Quantity)
                    throw new InvalidOperationException(
                        $"'{product.Name}' için yeterli stok yok. Mevcut: {product.Stock}");

                product.Stock -= item.Quantity;
                product.UpdatedAt = DateTime.UtcNow;

                order.Items.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                total += product.Price * item.Quantity;
            }

            order.TotalAmount = total;
            db.Orders.Add(order);
            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            // Response için navigation property'leri yükle
            await db.Entry(order)
                .Collection(o => o.Items)
                .Query()
                .Include(i => i.Product)
                .LoadAsync(ct);

            return MapToDto(order);
        }
        catch (DbUpdateConcurrencyException)
        {
            await tx.RollbackAsync(ct);
            throw new InvalidOperationException("Stok çakışması, lütfen tekrar deneyin.");
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<IEnumerable<OrderDto>> GetUserOrdersAsync(Guid userId, CancellationToken ct = default)
    {
        var orders = await db.Orders
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync(ct);

        return orders.Select(MapToDto);
    }

    private static OrderDto MapToDto(Order o) => new(
        o.Id,
        o.Status.ToString(),
        o.TotalAmount,
        o.CreatedAt,
        o.Items.Select(i => new OrderItemDto(
            i.ProductId,
            i.Product?.Name ?? "",
            i.Quantity,
            i.UnitPrice
        )).ToList()
    );
}