using Domain.Entities;

namespace Domain.Interfaces;

public interface ICityRepository
{
    Task<bool> AddCityAsync(City city);
    Task<bool> UpdateCityAsync(City city);
    Task<bool> DeleteCityAsync(int id);
    Task<City?> GetCityAsync(int id);
    Task<City?> GextCityByNameAsync(string name);
    Task<List<City>> GetCitiesAsync();
    Task<List<City>> SearchCitiesAsync(string name);
    Task<int> GetCitiesCountAsync();
}
