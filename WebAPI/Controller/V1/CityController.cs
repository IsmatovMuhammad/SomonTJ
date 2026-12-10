using Application.DTOs.Category;
using Application.DTOs.City;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controller;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CityController(ICityService cityService) : ControllerBase
{
    private readonly ICityService service = cityService;

    [HttpGet]
    public async Task<ApiResponse<List<CityResponseDto>>> GetCitiesAsync()
    {
        return await service.GetCitiesAsync();
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddCityAsync(CityCreateDto city)
    {
        return await service.AddCityAsync(city);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateCityAsync(int id, CityUpdateDto city)
    {
        return await service.UpdateCityAsync(id, city);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteCityAsync(int id)
    {
        return await service.DeleteCityAsync(id);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<CityResponseDto>> GetCityAsync(int id)
    {
        return await service.GetCityAsync(id);
    }

    [HttpGet("By Name")]
    public async Task<ApiResponse<CityResponseDto>> GetCityByNameAsync(string name)
    {
        return await service.GetCityByNameAsync(name);
    }

    [HttpGet("Search by name")]
    public async Task<ApiResponse<List<CityResponseDto>>> SearchCitiesAsync(string name)
    {
        return await service.SearchCitiesAsync(name);
    }

    [HttpGet("City Count")]
    public async Task<ApiResponse<int>> GetCitiesCountAsync()
    {
        return await service.GetCitiesCountAsync();
    }
}
