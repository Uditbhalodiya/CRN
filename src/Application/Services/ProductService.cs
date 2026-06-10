using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper _mapper)
    {
        _unitOfWork = unitOfWork;
        this._mapper = _mapper;
    }

    public async Task<(List<ProductDto> Items, int TotalCount)> GetProductsAsync(int pageNumber, int pageSize)
    {
        var (products, totalCount) = await _unitOfWork.Products.GetPagedProductsWithItemsAsync(pageNumber, pageSize);
        var productDtos = _mapper.Map<List<ProductDto>>(products);
        return (productDtos, totalCount);
    }

    public async Task<ProductDto> GetProductByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetProductWithItemsAsync(id);
        if (product == null)
        {
            throw new NotFoundException(nameof(Product), id);
        }

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto dto, string username)
    {
        var product = _mapper.Map<Product>(dto);
        product.CreatedBy = username;
        product.CreatedOn = DateTime.UtcNow;

        foreach (var item in product.Items)
        {
            // Optional: set parent product reference if needed, EF handles it automatically
        }

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.CompleteAsync();

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> UpdateProductAsync(int id, UpdateProductDto dto, string username)
    {
        var product = await _unitOfWork.Products.GetProductWithItemsAsync(id);
        if (product == null)
        {
            throw new NotFoundException(nameof(Product), id);
        }

        product.ProductName = dto.ProductName;
        product.ModifiedBy = username;
        product.ModifiedOn = DateTime.UtcNow;

        // Update items collections
        // 1. Remove items not present in update DTO
        var dtoItemIds = dto.Items.Where(i => i.Id.HasValue).Select(i => i.Id!.Value).ToList();
        var itemsToRemove = product.Items.Where(i => !dtoItemIds.Contains(i.Id)).ToList();
        foreach (var item in itemsToRemove)
        {
            product.Items.Remove(item);
        }

        // 2. Add or Update items
        foreach (var dtoItem in dto.Items)
        {
            if (dtoItem.Id.HasValue)
            {
                var existingItem = product.Items.FirstOrDefault(i => i.Id == dtoItem.Id.Value);
                if (existingItem != null)
                {
                    existingItem.Quantity = dtoItem.Quantity;
                }
            }
            else
            {
                product.Items.Add(new Item
                {
                    Quantity = dtoItem.Quantity
                });
            }
        }

        await _unitOfWork.CompleteAsync();

        return _mapper.Map<ProductDto>(product);
    }

    public async Task DeleteProductAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            throw new NotFoundException(nameof(Product), id);
        }

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.CompleteAsync();
    }
}
