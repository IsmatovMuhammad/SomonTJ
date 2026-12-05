using Application.DTOs.Category;
using Application.Interfaces;
using Application.Response;
using Application.Responses;
using Domain.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebAPI.Controller;

[ApiController]
[Route("api/[controller]")]


public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    private readonly ICategoryService service = categoryService;

    [HttpGet]
    public async Task<PagedResult<List<CategoryResponseDto>>> GetCategories([FromQuery] CategoryFilter? filter)
    {
        return await service.GetCategories(filter);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddCategory(CategoryCreateDto category)
    {
        return await service.AddCategory(category);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateCategory(int id, CategoryUpdateDto category)
    {
        return await service.UpdateCategory(id, category);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteCategory(int id)
    {
        return await service.DeleteCategory(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<CategoryResponseDto>> GetCategoryByName([FromQuery] string name)
    {
        return await service.GetCategoryByName(name);
    }

    [HttpGet("Get category by id")]
    public async Task<ApiResponse<CategoryResponseDto>> GetByIdCategory([FromQuery] int id)
    {
        return await service.GetByIdCategory(id);
    }

    [HttpGet("Get amount of categories")]
    public async Task<ApiResponse<int>> GetAmountOfCategories([FromQuery] CategoryFilter? filter)
    {
        return await service.GetAmountOfCategories(filter);
    }
}
