using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IFavoriteRepository
{
    Task<bool> AddFavorite(Favorite favorite);
    Task<bool> DeleteFavorite(int userId, int productId);
    Task<bool> DeleteFavorite(int id);
    Task<Favorite?> GetFavorite(int id);
    Task<(List<Favorite> Favorites, int TotalRecords)> GetUserFavorites(FavoriteFilter favoriteFilter, int userId);
    Task<(List<Favorite> Favorites, int TotalRecords)> GetProductFavorites(FavoriteFilter favoriteFilter, int productId);
    Task<bool> IsFavorite(int userId, int productId);
    Task<int> GetFavoritesCount(int userId);
}
