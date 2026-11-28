
using System.Net;
using Application.DTOs.Category;
using Application.DTOs.City;
using Application.Interfaces;
using Application.Responses;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Service;

public class CityService(ICityRepository cityRepository) : ICityService
{
    private readonly ICityRepository repository = cityRepository;

    public async Task<ApiResponse<bool>> AddCityAsync(CityCreateDto city)
    {
        var existing = await repository.GextCityByNameAsync(city.Name);

        if (existing != null)
            return new ApiResponse<bool>(HttpStatusCode.Conflict, "City already exists !", false);

        var newCity = new City
        {
            Name = city.Name
        };

        var res = await repository.AddCityAsync(newCity);

        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "City added !", true)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "City not added !", false);
    }

    public async Task<ApiResponse<bool>> UpdateCityAsync(int id, CityUpdateDto city)
    {
        var existing = await repository.GetCityAsync(id);

        if (existing == null)
            return new ApiResponse<bool>(HttpStatusCode.NotFound, "City not found !", false);

        existing.Name = city.Name;

        var res = await repository.UpdateCityAsync(existing);

        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "City updated !", true)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "City not updated !", false);
    }

    public async Task<ApiResponse<bool>> DeleteCityAsync(int id)
    {
        var existing = await repository.GetCityAsync(id);

        if (existing == null)
            return new ApiResponse<bool>(HttpStatusCode.NotFound, "City not found !", false);

        var res = await repository.DeleteCityAsync(id);

        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "City deleted !", true)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "City not deleted !", false);
    }

    public async Task<ApiResponse<CityResponseDto>> GetCityAsync(int id)
    {
        var conn = await repository.GetCityAsync(id);

        if (conn == null)
            return new ApiResponse<CityResponseDto>(HttpStatusCode.NotFound, "City not found !", null!);

        var city = new CityResponseDto
        {
            Id = conn.Id,
            Name = conn.Name
        };

        return new ApiResponse<CityResponseDto>(HttpStatusCode.OK, "City by id !", city);
    }

    public async Task<ApiResponse<CityResponseDto>> GetCityByNameAsync(string name)
    {
        var conn = await repository.GextCityByNameAsync(name);

        if (conn == null)
            return new ApiResponse<CityResponseDto>(HttpStatusCode.NotFound, "City not found !", null!);

        var city = new CityResponseDto
        {
            Id = conn.Id,
            Name = conn.Name
        };

        return new ApiResponse<CityResponseDto>(HttpStatusCode.OK, "City by name !", city);
    }

    public async Task<ApiResponse<List<CityResponseDto>>> GetCitiesAsync()
    {
        var conn = await repository.GetCitiesAsync();

        var cities = conn.Select(x => new CityResponseDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();

        return new ApiResponse<List<CityResponseDto>>(HttpStatusCode.OK, "All cities !", cities);
    }

    public async Task<ApiResponse<List<CityResponseDto>>> SearchCitiesAsync(string name)
    {
        var conn = await repository.SearchCitiesAsync(name);

        var cities = conn.Select(x => new CityResponseDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();

        return new ApiResponse<List<CityResponseDto>>(HttpStatusCode.OK, "Search cities !", cities);
    }

    public async Task<ApiResponse<int>> GetCitiesCountAsync()
    {
        var conn = await repository.GetCitiesCountAsync();

        return new ApiResponse<int>(HttpStatusCode.OK, "Amount of cities !", conn);
    }
}
