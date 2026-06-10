using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs;

namespace Application.Interfaces;

public interface IProductService
{
    Task<(List<ProductDto> Items, int TotalCount)> GetProductsAsync(int pageNumber, int pageSize);
    Task<ProductDto> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductDto dto, string username);
    Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto, string username);
    Task DeleteProductAsync(int id);
}
