using Ecommerce.Application.Common;
using Ecommerce.Application.Interfaces;
using Ecommerce.Domain.Entities;
using Ecommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<IReadOnlyList<Product>> GetAllAsync()
        => await _set
            .Include(p => p.Category)
            .ToListAsync();

    public override async Task<Product?> GetByIdAsync(int id)
        => await _set
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<PagedResult<Product>> GetPagedAsync(PaginationParams p)
    {
        var query = _set
            .AsNoTracking()
            .Include(x => x.Category);

        var total = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Id)
            .Skip((p.PageNumber - 1) * p.PageSize)
            .Take(p.PageSize)
            .ToListAsync();

        return new PagedResult<Product>
        {
            Items = items,
            TotalCount = total,
            PageNumber = p.PageNumber,
            PageSize = p.PageSize
        };
    }
}