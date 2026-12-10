using Application.DTOs.Product;
using Application.Interfaces;
using Application.Response;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controller;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]

public class ProductController(IProductService productService) : ControllerBase
{
    private readonly IProductService service = productService;

    [HttpGet]
    public async Task<PagedResult<List<ProductResponseDto>>> GetProducts([FromQuery] ProductFilter filter)
    {
        return await service.GetProducts(filter);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddProduct(ProductCreateDto product)
    {
        return await service.AddProduct(product);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateProduct(int id, ProductUpdateDto product)
    {
        
        return await service.UpdateProduct(id, product);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteProduct(int id)
    {
        return await service.DeleteProduct(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<ProductResponseDto>> GetProduct(int id)
    {
        return await service.GetProduct(id);
    }

    [HttpGet("Search product by name")]
    public async Task<ApiResponse<List<ProductResponseDto>>> SearchProducts(string name)
    {
        return await service.SearchProducts(name);
    }

    [HttpGet("get product by categoryId")]
    public async Task<ApiResponse<List<ProductResponseDto>>> GetProductsByCategory(int categoryId)
    {
        return await service.GetProductsByCategory(categoryId);
    }

    [HttpGet("Get product by cityId")]
    public async Task<ApiResponse<List<ProductResponseDto>>> GetProductsByCity(int cityId)
    {
        return await service.GetProductsByCity(cityId);
    }

    [HttpGet("Get product by UserId")]
    public async Task<ApiResponse<List<ProductResponseDto>>> GetProductsByUser(int userId)
    {
        return await service.GetProductsByUser(userId);
    }

    [HttpGet("Get product by minprice maxprice")]
    public async Task<ApiResponse<List<ProductResponseDto>>> GetProductsByPrice(decimal minPrice, decimal maxPrice)
    {
        return await service.GetProductsByPrice(minPrice, maxPrice);
    }

    [HttpGet("Change product status")]
    public async Task<ApiResponse<bool>> ChangeProductStatus(int id, bool isActive)
    {
        return await service.ChangeProductStatus(id, isActive);
    }

    [HttpGet("Product count")]
    public async Task<ApiResponse<int>> GetProductsCount()
    {
        return await service.GetProductsCount();
    }
}
