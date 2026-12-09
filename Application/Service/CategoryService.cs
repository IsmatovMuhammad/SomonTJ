
using System.Net;
using System.Text.Json;
using Application.DTOs.Category;
using Application.Interfaces;
using Application.Response;
using Application.Responses;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;

namespace Application.Service;

public class CategoryService(
    ICategoryRepository categoryRepository,
    CacheService cacheService) : ICategoryService
{
    private readonly CacheService cache = cacheService;
    private readonly ICategoryRepository repository = categoryRepository;

    private CategoryResponseDto ToDto(Category category)
    {
        return new CategoryResponseDto
        {
            Name = category.Name,
        };
    }

    public async Task<ApiResponse<bool>> AddCategory(CategoryCreateDto category)
    {
        var categ = new Category
        {
            Name = category.Name
        };

        var res = await repository.AddCategory(categ);

        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Category added !", true)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Category not added !", false);
    }

    public async Task<ApiResponse<bool>> UpdateCategory(int id, CategoryUpdateDto category)
    {
        var categ = new Category
        {
            Id = id,
            Name = category.Name
        };

        var res = await repository.UpdateCategory(categ);

        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Category updated !", true)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Category not updated !", false);
    }

    public async Task<ApiResponse<bool>> DeleteCategory(int id)
    {
        var res = await repository.DeleteCategory(id);

        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Category deleted !", true)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Category not deleted !", false);
    }

    public async Task<ApiResponse<CategoryResponseDto>> GetCategoryByName(string name)
    {
        var key = $"category_{name}";
        var ch = await cache.GetAsync<CategoryResponseDto>(key);
        if(ch is not null)
        {
            return new ApiResponse<CategoryResponseDto>(HttpStatusCode.OK, "Category by name", ch);
        }

        var conn = await repository.GetByNameCategory(name);

        if (conn == null)
            return new ApiResponse<CategoryResponseDto>(HttpStatusCode.NotFound, "Not found !", null);

        var categ = new CategoryResponseDto
        {
            Id = conn.Id,
            Name = conn.Name
        };

        var dto = ToDto(conn);
        await cache.SetAsync(key, dto, TimeSpan.FromMinutes(5));
        
        return new ApiResponse<CategoryResponseDto>(HttpStatusCode.OK, "Success !", categ);
    }

    public async Task<ApiResponse<CategoryResponseDto>> GetByIdCategory(int id)
    {
        var key = $"category_{id}";
        var ch = await cache.GetAsync<CategoryResponseDto>(key);
        if(ch is not null)
        {
            return new ApiResponse<CategoryResponseDto>(HttpStatusCode.OK, "Category by id", ch);
        }

        var conn = await repository.GetByIdCategory(id);

        if (conn == null)
            return new ApiResponse<CategoryResponseDto>(HttpStatusCode.NotFound, "Not found !", null);

        var categ = new CategoryResponseDto
        {
            Id = conn.Id,
            Name = conn.Name
        };

        var dto = ToDto(conn);
        await cache.SetAsync(key, dto, TimeSpan.FromMinutes(5));

        return new ApiResponse<CategoryResponseDto>(HttpStatusCode.OK, "Success !", categ);
    }

    public async Task<PagedResult<List<CategoryResponseDto>>> GetCategories(CategoryFilter? filter)
    {
        var key = $"category_{JsonSerializer.Serialize(filter)}";

        var ch = await cache.GetAsync<CategoryResponseDto>(
            HttpStatusCode.OK, "Products of the list", cache);

        var (categories, total) = await repository.GetAllCategory(filter);

        var result = categories.Select(x => new CategoryResponseDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();

        return new PagedResult<List<CategoryResponseDto>>
        {
            Data = result,
            TotalRecords = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<ApiResponse<int>> GetAmountOfCategories(CategoryFilter? filter)
    {
        filter ??= new CategoryFilter();

        var (_, total) = await repository.GetAllCategory(filter);

        return new ApiResponse<int>(HttpStatusCode.OK, "Amount of categories !", total);
    }
}
