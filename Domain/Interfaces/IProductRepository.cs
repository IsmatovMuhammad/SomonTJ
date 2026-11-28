using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IProductRepository
{
    Task<bool> AddProduct(Product product);
    Task<bool> UpdateProduct(Product product);
    Task<bool> DeleteProduct(int id);

    Task<Product?> GetProduct(int id);
    Task<(List<Product> Products, int TotalRecords)> GetProducts(ProductFilter filter);

    Task<List<Product>> SearchProducts(string name);
    Task<List<Product>> GetProductsByCategory(int categoryId);
    Task<List<Product>> GetProductsByCity(int cityId);
    Task<List<Product>> GetProductsByUser(int userId);

    Task<List<Product>> GetProductsByPrice(decimal minPrice, decimal maxPrice);

    Task<bool> ChangeProductStatus(int id, bool isActive);

    Task<int> GetProductsCount();
}
