
using Application.DTOs.Category;
using Application.DTOs.City;
using Application.Responses;

namespace Application.Interfaces;

public interface ICityService
{
    Task<ApiResponse<bool>> AddCityAsync(CityCreateDto city);
    Task<ApiResponse<bool>> UpdateCityAsync(int id, CityUpdateDto city);
    Task<ApiResponse<bool>> DeleteCityAsync(int id);

    Task<ApiResponse<CityResponseDto>> GetCityAsync(int id);
    Task<ApiResponse<CityResponseDto>> GetCityByNameAsync(string name);
    Task<ApiResponse<List<CityResponseDto>>> GetCitiesAsync();
    Task<ApiResponse<List<CityResponseDto>>> SearchCitiesAsync(string name);
    Task<ApiResponse<int>> GetCitiesCountAsync();
}
