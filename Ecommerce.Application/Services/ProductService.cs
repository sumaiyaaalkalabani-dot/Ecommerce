using Ecommerce.Application.Common;
using Ecommerce.Application.DTOs;
using Ecommerce.Application.Interfaces;
using Ecommerce.Application.Mappings;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _products;

    public ProductService(IProductRepository products)
        => _products = products;

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync()
    {
        var products = await _products.GetAllAsync();
        return products.Select(p => p.ToDto()).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _products.GetByIdAsync(id);
        return product?.ToDto();
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId
        };

        await _products.AddAsync(product);
        await _products.SaveChangesAsync();

        var created = await _products.GetByIdAsync(product.Id);
        return created!.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _products.GetByIdAsync(id);

        if (product is null)
            return false;

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;

        _products.Update(product);
        await _products.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _products.GetByIdAsync(id);

        if (product is null)
            return false;

        _products.Delete(product);
        await _products.SaveChangesAsync();

        return true;
    }

    public async Task<PagedResult<ProductDto>> GetPagedAsync(
        PaginationParams p)
    {
        var page = await _products.GetPagedAsync(p);

        return new PagedResult<ProductDto>
        {
            Items = page.Items.Select(x => x.ToDto()).ToList(),
            TotalCount = page.TotalCount,
            PageNumber = page.PageNumber,
            PageSize = page.PageSize
        };
    }
}