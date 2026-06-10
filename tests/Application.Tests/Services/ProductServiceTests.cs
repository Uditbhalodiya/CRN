using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using Xunit;
using AutoMapper;
using Application.DTOs;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _mockUow;
    private readonly Mock<IProductRepository> _mockProductRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _mockUow = new Mock<IUnitOfWork>();
        _mockProductRepo = new Mock<IProductRepository>();
        _mockMapper = new Mock<IMapper>();
        
        _mockUow.Setup(u => u.Products).Returns(_mockProductRepo.Object);
        _service = new ProductService(_mockUow.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenProductDoesNotExist_ShouldThrowNotFoundException()
    {
        // Arrange
        _mockProductRepo.Setup(r => r.GetProductWithItemsAsync(It.IsAny<int>()))
            .ReturnsAsync((Product?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _service.GetProductByIdAsync(1));
    }

    [Fact]
    public async Task GetProductByIdAsync_WhenProductExists_ShouldReturnMappedProductDto()
    {
        // Arrange
        var product = new Product { Id = 1, ProductName = "Test Product" };
        var dto = new ProductDto { Id = 1, ProductName = "Test Product" };

        _mockProductRepo.Setup(r => r.GetProductWithItemsAsync(1))
            .ReturnsAsync(product);
        _mockMapper.Setup(m => m.Map<ProductDto>(product))
            .Returns(dto);

        // Act
        var result = await _service.GetProductByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test Product", result.ProductName);
    }

    [Fact]
    public async Task CreateProductAsync_ShouldAddProductAndSave()
    {
        // Arrange
        var createDto = new CreateProductDto { ProductName = "New Product" };
        var product = new Product { ProductName = "New Product" };
        var expectedDto = new ProductDto { Id = 10, ProductName = "New Product" };

        _mockMapper.Setup(m => m.Map<Product>(createDto)).Returns(product);
        _mockMapper.Setup(m => m.Map<ProductDto>(product)).Returns(expectedDto);

        // Act
        var result = await _service.CreateProductAsync(createDto, "test-user");

        // Assert
        _mockProductRepo.Verify(r => r.AddAsync(product), Times.Once);
        _mockUow.Verify(u => u.CompleteAsync(), Times.Once);
        Assert.Equal(10, result.Id);
    }
}
