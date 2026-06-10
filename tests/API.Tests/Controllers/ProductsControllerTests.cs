using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Xunit;
using Application.DTOs;
using Infrastructure.Data;

namespace API.Tests.Controllers;

public class ProductsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public ProductsControllerTests(WebApplicationFactory<Program> factory)
    {
        System.Environment.SetEnvironmentVariable("UseInMemoryDatabase", "true");
        _factory = factory;
    }

    private async Task<string> GetAuthTokenAsync(HttpClient client, string username = "testuser", string password = "Password123!")
    {
        // Register user
        var regResponse = await client.PostAsJsonAsync("/api/auth/register", new LoginDto
        {
            Username = username,
            Password = password
        });

        if (!regResponse.IsSuccessStatusCode)
        {
            var err = await regResponse.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Registration failed: Status={regResponse.StatusCode}, Body={err}");
        }

        // Login user
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new LoginDto
        {
            Username = username,
            Password = password
        });

        if (!loginResponse.IsSuccessStatusCode)
        {
            var err = await loginResponse.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Login failed: Status={loginResponse.StatusCode}, Body={err}");
        }

        var tokenDto = await loginResponse.Content.ReadFromJsonAsync<TokenDto>();
        return tokenDto!.AccessToken;
    }

    [Fact]
    public async Task GetProducts_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/v1/products");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateAndGetProduct_WithAuthentication_ShouldSucceed()
    {
        // Arrange
        var client = _factory.CreateClient();
        var token = await GetAuthTokenAsync(client, "testuser1", "Pass123!_");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createDto = new CreateProductDto
        {
            ProductName = "Integration Test Product",
            Items = new List<CreateItemDto>
            {
                new CreateItemDto { Quantity = 5 }
            }
        };

        // Act - Create Product
        var createResponse = await client.PostAsJsonAsync("/api/v1/products", createDto);

        // Assert Create
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var createdProduct = await createResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(createdProduct);
        Assert.Equal("Integration Test Product", createdProduct.ProductName);
        Assert.Single(createdProduct.Items);
        Assert.Equal(5, createdProduct.Items[0].Quantity);

        // Act - Get Products List
        var getResponse = await client.GetAsync("/api/v1/products");

        // Assert Get List
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidData_ShouldReturnBadRequestWithValidationDetails()
    {
        // Arrange
        var client = _factory.CreateClient();
        var token = await GetAuthTokenAsync(client, "testuser2", "Pass123!_");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var createDto = new CreateProductDto
        {
            ProductName = "", // Invalid: Empty Name
            Items = new List<CreateItemDto>
            {
                new CreateItemDto { Quantity = 0 } // Invalid: Quantity <= 0
            }
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/v1/products", createDto);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errorContent = await response.Content.ReadAsStringAsync();
        Assert.Contains("Product name is required.", errorContent);
        Assert.Contains("Quantity must be greater than 0.", errorContent);
    }
}
