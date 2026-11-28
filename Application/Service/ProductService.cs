
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository(DataBase dataBase) : IProductRepository
{
    private readonly DataBase data = dataBase;

    public async Task<bool> AddProduct(Product product)
    {
        await data.Products.AddAsync(product);
        return await data.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateProduct(Product product)
    {
        var upd = await data.Products.FirstOrDefaultAsync(x => x.Id == product.Id);

        if (upd == null)
            return false;

        upd.Title = product.Title;
        upd.Price = product.Price;
        upd.CategoryId = product.CategoryId;
        upd.CityId = product.CityId;
        upd.UserId = product.UserId;
        upd.IsActive = product.IsActive;

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteProduct(int id)
    {
        var product = await data.Products.FirstOrDefaultAsync(x => x.Id == id);

        if (product == null)
            return false;

        data.Products.Remove(product);
        return await data.SaveChangesAsync() > 0;
    }

    public async Task<Product?> GetProduct(int id)
    {
        return await data.Products.AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.City)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(List<Product> Products, int TotalRecords)> GetProducts(ProductFilter filter)
    {
        IQueryable<Product> products = data.Products.AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.City);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim().ToLower();
            products = products.Where(x => x.Title.ToLower().Contains(search));
        }

        if (filter.CategoryId.HasValue)
            products = products.Where(x => x.CategoryId == filter.CategoryId.Value);

        if (filter.CityId.HasValue)
            products = products.Where(x => x.CityId == filter.CityId.Value);

        if (filter.UserId.HasValue)
            products = products.Where(x => x.UserId == filter.UserId.Value);

        if (filter.MinPrice.HasValue)
            products = products.Where(x => x.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            products = products.Where(x => x.Price <= filter.MaxPrice.Value);

        if (filter.IsActive.HasValue)
            products = products.Where(x => x.IsActive == filter.IsActive.Value);

        var totalRecords = await products.CountAsync();

        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);

        var result = await products
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (result, totalRecords);
    }

    public async Task<List<Product>> SearchProducts(string name)
    {
        return await data.Products.AsNoTracking()
            .Where(x => x.Title.ToLower().Contains(name.ToLower()))
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<List<Product>> GetProductsByCategory(int categoryId)
    {
        return await data.Products.AsNoTracking()
            .Where(x => x.CategoryId == categoryId)
            .ToListAsync();
    }

    public async Task<List<Product>> GetProductsByCity(int cityId)
    {
        return await data.Products.AsNoTracking()
            .Where(x => x.CityId == cityId)
            .ToListAsync();
    }

    public async Task<List<Product>> GetProductsByUser(int userId)
    {
        return await data.Products.AsNoTracking()
            .Where(x => x.UserId == userId)
            .ToListAsync();
    }

    public async Task<List<Product>> GetProductsByPrice(decimal minPrice, decimal maxPrice)
    {
        return await data.Products.AsNoTracking()
            .Where(x => x.Price >= minPrice && x.Price <= maxPrice)
            .OrderBy(x => x.Price)
            .ToListAsync();
    }

    public async Task<bool> ChangeProductStatus(int id, bool isActive)
    {
        var product = await data.Products.FirstOrDefaultAsync(x => x.Id == id);

        if (product == null)
            return false;

        product.IsActive = isActive;
        return await data.SaveChangesAsync() > 0;
    }

    public async Task<int> GetProductsCount()
    {
        return await data.Products.CountAsync();
    }
}
