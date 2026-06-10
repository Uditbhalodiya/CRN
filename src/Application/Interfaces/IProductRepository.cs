using System.Collections.Generic;
using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<Product?> GetProductWithItemsAsync(int id);
    Task<(List<Product> Items, int TotalCount)> GetPagedProductsWithItemsAsync(int pageNumber, int pageSize);
}
