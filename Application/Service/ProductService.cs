
using System.Globalization;
using System.Net;
using Application.DTOs.Product;
using Application.Interfaces;
using Application.Response;
using Application.Responses;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;

namespace Application.Service;

public class ProductService(
    IProductRepository productRepository,
    CacheService cacheService) : IProductService
{
    private readonly CacheService cache = cacheService;
    private readonly IProductRepository repository = productRepository;

    private ProductResponseDto ToDto(Product product)
    {
        return new ProductResponseDto
        {
            Name = product.Title,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CityId = product.CityId,
            UserId = product.UserId,
        };
    }

    public async Task<ApiResponse<bool>> AddProduct(ProductCreateDto product)
    {
        var newProduct = new Product
        {
            Title = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CityId = product.CityId,
            UserId = product.UserId
        };

        var res = await repository.AddProduct(newProduct);

        return new ApiResponse<bool>(
            HttpStatusCode.OK, "Product added!", res);
    }

    public async Task<ApiResponse<bool>> UpdateProduct(int id, ProductUpdateDto product)
    {
        var newProduct = new Product
        {
            Id = id,
            Title = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,
            CityId = product.CityId,
            UserId = product.UserId
        };

        var res = await repository.UpdateProduct(newProduct);

        return new ApiResponse<bool>(
            HttpStatusCode.OK, "Product updated!", res);
    }

    public async Task<ApiResponse<bool>> DeleteProduct(int id)
    {
        var res = await repository.DeleteProduct(id);

        return new ApiResponse<bool>(
            HttpStatusCode.OK, "Product deleted!", res);
    }

    public async Task<ApiResponse<ProductResponseDto>> GetProduct(int id)
    {
        var key = $"product_{id}";
        var ch = await cache.GetAsync<ProductResponseDto>(key);
        if(ch is not null)
        {
            return new ApiResponse<ProductResponseDto>(HttpStatusCode.OK, "Product by id", ch);
        }

        var res = await repository.GetProduct(id);
        if (res == null)
            return new ApiResponse<ProductResponseDto>(
                HttpStatusCode.NotFound, "Product not found!", null);

        var dto = ToDto(res);
        await cache.SetAsync(key, dto, TimeSpan.FromMinutes(5));

        return new ApiResponse<ProductResponseDto>(
            HttpStatusCode.OK, "Product by id!", ToDto(res));
    }
    
    public async Task<ApiResponse<List<ProductResponseDto>>> GetProducts(ProductFilter filter)
    {
        var res = await repository.GetProducts(filter);

        var products = res.Products.Select(x => ToDto(x)).ToList();

        return new ApiResponse<List<ProductResponseDto>>(
            HttpStatusCode.OK, "Products retrieved!", products);
    }

    public async Task<ApiResponse<List<ProductResponseDto>>> SearchProducts(string name)
    {
        var res = await repository.SearchProducts(name);

        var products = res.Select(x => ToDto(x)).ToList();

        return new ApiResponse<List<ProductResponseDto>>(
            HttpStatusCode.OK, "Products searched!", products);
    }

    public async Task<ApiResponse<List<ProductResponseDto>>> GetProductsByCategory(int categoryId)
    {
        var res = await repository.GetProductsByCategory(categoryId);

        var products = res.Select(x => ToDto(x)).ToList();

        return new ApiResponse<List<ProductResponseDto>>(
            HttpStatusCode.OK, "Products by category!", products);
    }

    public async Task<ApiResponse<List<ProductResponseDto>>> GetProductsByCity(int cityId)
    {
        var res = await repository.GetProductsByCity(cityId);

        var products = res.Select(x => ToDto(x)).ToList();

        return new ApiResponse<List<ProductResponseDto>>(
            HttpStatusCode.OK, "Products by city!", products);
    }

    public async Task<ApiResponse<List<ProductResponseDto>>> GetProductsByUser(int userId)
    {
        var res = await repository.GetProductsByUser(userId);

        var products = res.Select(x => ToDto(x)).ToList();

        return new ApiResponse<List<ProductResponseDto>>(
            HttpStatusCode.OK, "Products by user!", products);
    }

    public async Task<ApiResponse<List<ProductResponseDto>>> GetProductsByPrice(
        decimal minPrice, decimal maxPrice)
    {
        var res = await repository.GetProductsByPrice(minPrice, maxPrice);

        var products = res.Select(x => ToDto(x)).ToList();

        return new ApiResponse<List<ProductResponseDto>>(
            HttpStatusCode.OK, "Products by price!", products);
    }

    public async Task<ApiResponse<bool>> ChangeProductStatus(int id, bool isActive)
    {
        var res = await repository.ChangeProductStatus(id, isActive);

        return new ApiResponse<bool>(
            HttpStatusCode.OK, "Product status changed!", res);
    }

    public async Task<ApiResponse<int>> GetProductsCount()
    {
        var res = await repository.GetProductsCount();

        return new ApiResponse<int>(
            HttpStatusCode.OK, "Products count!", res);
    }

    Task<PagedResult<List<ProductResponseDto>>> IProductService.GetProducts(ProductFilter filter)
    {
        throw new NotImplementedException();
    }

}
