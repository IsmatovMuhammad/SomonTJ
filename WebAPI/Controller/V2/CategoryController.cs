using Application.DTOs.Category;
using Application.Interfaces;
using Application.Response;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controller.V2;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    private readonly ICategoryService service = categoryService;
    [HttpGet]
    [Authorize(Roles = "Admin, User")]
    public async Task<PagedResult<List<CategoryResponseDto>>> GetCategories([FromQuery] CategoryFilter? filter)
    {
        return await service.GetCategories(filter);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<bool>> AddCategory(CategoryCreateDto category)
    {
        return await service.AddCategory(category);
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<bool>> UpdateCategory(int id, CategoryUpdateDto category)
    {
        return await service.UpdateCategory(id, category);
    }

    [HttpDelete]
    [Authorize(Roles = "Admin")]
    public async Task<ApiResponse<bool>> DeleteCategory(int id)
    {
        return await service.DeleteCategory(id);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin, User")]
    public async Task<ApiResponse<CategoryResponseDto>> GetCategoryByName([FromQuery] string name)
    {
        return await service.GetCategoryByName(name);
    }

    [HttpGet("Get category by id")]
    [Authorize(Roles = "Admin, User")]
    public async Task<ApiResponse<CategoryResponseDto>> GetByIdCategory([FromQuery] int id)
    {
        return await service.GetByIdCategory(id);
    }

    [HttpGet("Get amount of categories")]
    [Authorize(Roles = "Admin, User")]
    public async Task<ApiResponse<int>> GetAmountOfCategories([FromQuery] CategoryFilter? filter)
    {
        return await service.GetAmountOfCategories(filter);
    }
}
