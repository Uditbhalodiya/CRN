using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities;
using Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    private ApplicationDbContext ApplicationContext => (Context as ApplicationDbContext)!;

    public ProductRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Product?> GetProductWithItemsAsync(int id)
    {
        return await ApplicationContext.Products
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<(List<Product> Items, int TotalCount)> GetPagedProductsWithItemsAsync(int pageNumber, int pageSize)
    {
        var query = ApplicationContext.Products
            .AsNoTracking()
            .Include(p => p.Items);

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
