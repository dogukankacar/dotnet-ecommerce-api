using ECommerceAPI.Application.DTOs.Common;
using ECommerceAPI.Application.DTOs.Products;
using ECommerceAPI.Application.Services;
using ECommerceAPI.Domain.Entities;
using ECommerceAPI.Domain.Interfaces;
using ECommerceAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAPI.Infrastructure.Services;

public class ProductService(AppDbContext db, ICacheService cache) : IProductService
{
    private static string CacheKey(ProductFilter f)
        => $"products:{f.Page}:{f.PageSize}:{f.CategoryId}:{f.MinPrice}:{f.MaxPrice}:{f.Search}:{f.InStockOnly}";

    public async Task<PagedResult<ProductDto>> GetProductsAsync(ProductFilter filter, CancellationToken ct = default)
    {
        var cacheKey = CacheKey(filter);
        var cached = await cache.GetAsync<PagedResult<ProductDto>>(cacheKey, ct);
        if (cached is not null) return cached;

        var query = db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .AsQueryable();

        if (filter.CategoryId.HasValue)
            query = query.Where(p => p.CategoryId == filter.CategoryId);
        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice);
        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice);
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(p => p.Name.Contains(filter.Search));
        if (filter.InStockOnly == true)
            query = query.Where(p => p.Stock > 0);

        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(p => ToDto(p))
            .ToListAsync(ct);

        var result = new PagedResult<ProductDto>(items, total, filter.Page, filter.PageSize);
        await cache.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), ct);
        return result;
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var key = $"product:{id}";
        var cached = await cache.GetAsync<ProductDto>(key, ct);
        if (cached is not null) return cached;

        var product = await db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null) return null;

        var dto = ToDto(product);
        await cache.SetAsync(key, dto, TimeSpan.FromMinutes(10), ct);
        return dto;
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest req, CancellationToken ct = default)
    {
        var product = new Product
        {
            Name = req.Name,
            Description = req.Description,
            Price = req.Price,
            Stock = req.Stock,
            CategoryId = req.CategoryId
        };

        db.Products.Add(product);
        await db.SaveChangesAsync(ct);
        await cache.RemoveByPrefixAsync("products:", ct);

        // Category'yi yükle
        await db.Entry(product).Reference(p => p.Category).LoadAsync(ct);
        return ToDto(product);
    }

    public async Task<ProductDto?> UpdateAsync(Guid id, UpdateProductRequest req, CancellationToken ct = default)
    {
        var product = await db.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

        if (product is null) return null;

        if (req.Name is not null) product.Name = req.Name;
        if (req.Description is not null) product.Description = req.Description;
        if (req.Price.HasValue) product.Price = req.Price.Value;
        if (req.Stock.HasValue) product.Stock = req.Stock.Value;
        if (req.IsActive.HasValue) product.IsActive = req.IsActive.Value;

        product.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        await cache.RemoveAsync($"product:{id}", ct);
        await cache.RemoveByPrefixAsync("products:", ct);

        return ToDto(product);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var product = await db.Products.FindAsync([id], ct);
        if (product is null) return false;

        db.Products.Remove(product);
        await db.SaveChangesAsync(ct);

        await cache.RemoveAsync($"product:{id}", ct);
        await cache.RemoveByPrefixAsync("products:", ct);

        return true;
    }

    private static ProductDto ToDto(Product p) => new(
        p.Id, p.Name, p.Description, p.Price, p.Stock,
        p.Category?.Name ?? "", p.IsActive
    );
}