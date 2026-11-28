
using Application.DTOs.Category;
using Application.Response;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<bool>> AddCategory(CategoryCreateDto category);
    Task<ApiResponse<bool>> UpdateCategory(int id, CategoryUpdateDto category);
    Task<ApiResponse<bool>> DeleteCategory(int id);
    Task<ApiResponse<CategoryResponseDto>> GetCategoryByName(string name);
    Task<ApiResponse<CategoryResponseDto>> GetByIdCategory(int id);
    Task<PagedResult<List<CategoryResponseDto>>> GetCategories(CategoryFilter? filter);
    Task<ApiResponse<int>> GetAmountOfCategories(CategoryFilter? filter);
}
