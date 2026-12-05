
using Application.DTOs.Favorite;
using Application.Interfaces;
using Application.Response;
using Application.Responses;
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class FavoriteService(IFavoriteRepository favoriteRepository) : IFavoriteService
{
    private readonly IFavoriteRepository repository = favoriteRepository;

    public Task<ApiResponse<bool>> AddFavorite(FavoriteCreateDto favorite)
    {
        throw new NotImplementedException();
    }

    Task<ApiResponse<bool>> IFavoriteService.DeleteFavorite(int userId, int productId)
    {
        throw new NotImplementedException();
    }

    Task<ApiResponse<bool>> IFavoriteService.DeleteFavorite(int id)
    {
        throw new NotImplementedException();
    }

    Task<ApiResponse<FavoriteResponseDto>> IFavoriteService.GetFavorite(int id)
    {
        throw new NotImplementedException();
    }

    Task<PagedResult<List<FavoriteResponseDto>>> IFavoriteService.GetUserFavorites(FavoriteFilter filter, int userId)
    {
        throw new NotImplementedException();
    }

    Task<PagedResult<List<FavoriteResponseDto>>> IFavoriteService.GetProductFavorites(FavoriteFilter filter, int productId)
    {
        throw new NotImplementedException();
    }

    Task<ApiResponse<bool>> IFavoriteService.IsFavorite(int userId, int productId)
    {
        throw new NotImplementedException();
    }

    Task<ApiResponse<int>> IFavoriteService.GetFavoritesCount(int userId)
    {
        throw new NotImplementedException();
    }

}
