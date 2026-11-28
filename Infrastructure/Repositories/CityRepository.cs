
using Domain.Entities;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CityRepository(DataBase dataBase) : ICityRepository
{
    private readonly DataBase data = dataBase;

    public async Task<bool> AddCityAsync(City city)
    {
        await data.Cities.AddAsync(city);

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateCityAsync(City city)
    {
        var upd = await data.Cities
            .FirstOrDefaultAsync(x => x.Id == city.Id);

        if (upd == null)
            return false;

        upd.Name = city.Name;

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteCityAsync(int id)
    {
        var del = await data.Cities
            .FirstOrDefaultAsync(x => x.Id == id);

        if (del == null)
            return false;

        data.Cities.Remove(del);

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<City?> GetCityAsync(int id)
    {
        return await data.Cities.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<City?> GextCityByNameAsync(string name)
    {
        return await data.Cities.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name.ToLower() == name.ToLower());
    }

    public async Task<List<City>> GetCitiesAsync()
    {
        return await data.Cities.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<List<City>> SearchCitiesAsync(string name)
    {
        return await data.Cities.AsNoTracking()
            .Where(x => x.Name.ToLower().Contains(name.ToLower()))
            .OrderBy(x => x.Name).ToListAsync();
    }

    public async Task<int> GetCitiesCountAsync()
    {
        return await data.Cities.CountAsync();
    }
}
