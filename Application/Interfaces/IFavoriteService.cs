
using Application.DTOs.Favorite;
using Application.Response;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IFavoriteService
{
    Task<ApiResponse<bool>> AddFavorite(FavoriteCreateDto favorite);
    Task<ApiResponse<bool>> DeleteFavorite(int userId, int productId);
    Task<ApiResponse<bool>> DeleteFavorite(int id);
    Task<ApiResponse<FavoriteResponseDto>> GetFavorite(int id);
    Task<PagedResult<List<FavoriteResponseDto>>> GetUserFavorites(FavoriteFilter filter, int userId);
    Task<PagedResult<List<FavoriteResponseDto>>> GetProductFavorites(FavoriteFilter filter, int productId);
    Task<ApiResponse<bool>> IsFavorite(int userId, int productId);
    Task<ApiResponse<int>> GetFavoritesCount(int userId);
}
