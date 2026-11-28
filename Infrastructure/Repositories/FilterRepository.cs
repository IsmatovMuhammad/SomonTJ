
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class FavoriteRepository(DataBase dataBase) : IFavoriteRepository
{
    private readonly DataBase data = dataBase;

    public async Task<bool> AddFavorite(Favorite favorite)
    {
        var exists = await data.Favorites.AnyAsync(x =>
            x.UserId == favorite.UserId &&
            x.ProductId == favorite.ProductId);

        if (exists)
            return false;

        await data.Favorites.AddAsync(favorite);

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteFavorite(int userId, int productId)
    {
        var favorite = await data.Favorites
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.ProductId == productId);

        if (favorite == null)
            return false;

        data.Favorites.Remove(favorite);

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteFavorite(int id)
    {
        var favorite = await data.Favorites
            .FirstOrDefaultAsync(x => x.Id == id);

        if (favorite == null)
            return false;

        data.Favorites.Remove(favorite);

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<Favorite?> GetFavorite(int id)
    {
        return await data.Favorites.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(List<Favorite> Favorites, int TotalRecords)>
        GetUserFavorites(FavoriteFilter favoriteFilter, int userId)
    {
        var favorites = data.Favorites.AsNoTracking()
            .Where(x => x.UserId == userId);

        var totalRecords = await favorites.CountAsync();

        var page = Math.Max(1, favoriteFilter.Page);
        var pageSize = Math.Clamp(favoriteFilter.PageSize, 1, 100);

        var result = await favorites.OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();

        return (result, totalRecords);
    }

    public async Task<(List<Favorite> Favorites, int TotalRecords)>
        GetProductFavorites(FavoriteFilter favoriteFilter, int productId)
    {
        var favorites = data.Favorites.AsNoTracking()
            .Where(x => x.ProductId == productId);

        var totalRecords = await favorites.CountAsync();

        var page = Math.Max(1, favoriteFilter.Page);
        var pageSize = Math.Clamp(favoriteFilter.PageSize, 1, 100);

        var result = await favorites.OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();

        return (result, totalRecords);
    }

    public async Task<bool> IsFavorite(int userId, int productId)
    {
        return await data.Favorites.AnyAsync(x =>
            x.UserId == userId &&
            x.ProductId == productId);
    }

    public async Task<int> GetFavoritesCount(int userId)
    {
        return await data.Favorites.CountAsync(x => x.UserId == userId);
    }
}
