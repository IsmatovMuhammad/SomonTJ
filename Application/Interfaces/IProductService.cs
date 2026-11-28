
using Application.DTOs.Product;
using Application.Response;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IProductService
{
    Task<ApiResponse<bool>> AddProduct(ProductCreateDto product);
    Task<ApiResponse<bool>> UpdateProduct(int id, ProductUpdateDto product);
    Task<ApiResponse<bool>> DeleteProduct(int id);
    Task<ApiResponse<ProductResponseDto>> GetProduct(int id);
    Task<PagedResult<List<ProductResponseDto>>> GetProducts(ProductFilter filter);
    Task<ApiResponse<List<ProductResponseDto>>> SearchProducts(string name);
    Task<ApiResponse<List<ProductResponseDto>>> GetProductsByCategory(int categoryId);
    Task<ApiResponse<List<ProductResponseDto>>> GetProductsByCity(int cityId);
    Task<ApiResponse<List<ProductResponseDto>>> GetProductsByUser(int userId);
    Task<ApiResponse<List<ProductResponseDto>>> GetProductsByPrice(decimal minPrice, decimal maxPrice);
    Task<ApiResponse<bool>> ChangeProductStatus(int id, bool isActive);
    Task<ApiResponse<int>> GetProductsCount();
}
