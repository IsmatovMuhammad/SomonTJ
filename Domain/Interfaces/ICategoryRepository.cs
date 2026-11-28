using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface ICategoryRepository
{
    Task<(List<Category> Category, int TotalRecords)> GetAllCategory(CategoryFilter filter);
    Task<Category?> GetByIdCategory(int id);
    Task<bool> AddCategory(Category category);
    Task<bool> UpdateCategory(Category category);
    Task<bool> DeleteCategory(int id);
    Task<Category?> GetByNameCategory(string name);
    Task<(List<Category> Category, int TotalRecords)> SearchCategory(CategoryFilter filter, string search);
}
