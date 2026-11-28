using System.Reflection.Metadata.Ecma335;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Infrastructure.Repositories;

public class CategoryRepository(DataBase database) : ICategoryRepository
{
    private readonly DataBase data = database;
    public async Task<bool> AddCategory
    (Category category)
    {
        data.Add(category);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteCategory
    (int id)
    {
        var del = await data.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if(del != null)
        {
            data.Categories.Remove(del);
        }
        return await data.SaveChangesAsync() > 0;
    }

    public async Task<(List<Category> Category, int TotalRecords)> GetAllCategory
    (CategoryFilter categoryFilter)
    {
        IQueryable<Category> categories = data.Categories.AsNoTracking();

        var totalRecords = await categories.CountAsync();

        var page = Math.Max(1, categoryFilter.Page);
        var pageSize = Math.Clamp(categoryFilter.PageSize, 1, 100);

        var result = await categories
            .OrderBy(x => x.Id).Skip((page - 1) * pageSize)
            .Take(pageSize).ToListAsync();

        return (result, totalRecords);
    }

    public async Task<Category?> GetByIdCategory
    (int id)
    {
        var res = await data.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return res;
    }

    public async Task<Category?> GetByNameCategory
    (string name)
    {
        var res = await data.Categories.FirstOrDefaultAsync(x => x.Name == name);
        return res;
    }

    public async Task<(List<Category> Category, int TotalRecords)> SearchCategory
    (CategoryFilter categoryFilter, string search)
    {
        IQueryable<Category> categories =
            data.Categories.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var name = search.Trim().ToLower();

            categories = categories.Where(x =>
                x.Name.ToLower().Contains(name));
        }

        var totalRecords = await categories.CountAsync();

        var page = Math.Max(1, categoryFilter.Page);
        var pageSize = Math.Clamp(categoryFilter.PageSize, 1, 100);

        var result = await categories
            .OrderBy(x => x.Id).Skip((page - 1) * pageSize)
            .Take(pageSize).ToListAsync();

        return (result, totalRecords);
    }

    public async Task<bool> UpdateCategory
    (Category category)
    {
        var upd = await data.Categories.FirstOrDefaultAsync(x => x.Id == category.Id);

        if (upd != null)
        {
            upd.Name = category.Name;   
        }

        var res = await data.SaveChangesAsync();
        return res > 0;
    }

}
