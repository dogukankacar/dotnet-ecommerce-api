namespace ECommerceAPI.Application.DTOs.Common;

// Query parametreleri olarak gelir: ?Page=1&PageSize=10&CategoryId=...&MinPrice=50
public record ProductFilter
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public Guid? CategoryId { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public string? Search { get; init; }
    public bool? InStockOnly { get; init; }
}