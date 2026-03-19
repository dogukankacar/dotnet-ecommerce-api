namespace ECommerceAPI.Application.Services;

using ECommerceAPI.Application.DTOs.Common;
using ECommerceAPI.Application.DTOs.Products;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(ProductFilter filter, CancellationToken ct = default);
    Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken ct = default);
    Task<ProductDto?> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}