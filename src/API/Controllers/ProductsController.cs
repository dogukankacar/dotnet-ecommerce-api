namespace ECommerceAPI.API.Controllers;

using ECommerceAPI.Application.DTOs.Common;
using ECommerceAPI.Application.DTOs.Products;
using ECommerceAPI.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService products) : ControllerBase
{
    // Herkese açık — JWT gerekmez
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] ProductFilter filter)
        => Ok(await products.GetProductsAsync(filter));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var product = await products.GetByIdAsync(id);
        return product is null ? NotFound() : Ok(product);
    }

    // Sadece Admin rolü
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateProductRequest req)
    {
        var product = await products.CreateAsync(req);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(Guid id, UpdateProductRequest req)
    {
        var product = await products.UpdateAsync(id, req);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await products.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }
}