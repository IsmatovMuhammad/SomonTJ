using Application.DTOs.Favorite;
using Application.Interfaces;
using Application.Response;
using Application.Responses;
using Microsoft.AspNetCore.Mvc;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Asp.Versioning;

namespace WebAPI.Controller;

[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]

public class FavoriteController(IFavoriteService favoriteService) : ControllerBase
{
    private readonly IFavoriteService service = favoriteService;

    [HttpGet("{userId:int}")]
    public async Task<PagedResult<List<FavoriteResponseDto>>> GetUserFavorites([FromQuery] FavoriteFilter filter, int userId)
    {
        return await service.GetUserFavorites(filter, userId);
    }

    [HttpGet("{productId:int}")]
    public async Task<PagedResult<List<FavoriteResponseDto>>> GetProductFavorites([FromQuery] FavoriteFilter filter, int productId)
    {
        return await service.GetProductFavorites(filter, productId);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddFavorite(FavoriteCreateDto favorite)
    {
        return await service.AddFavorite(favorite);
    }

    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteFavorite(int userId, int productId)
    {
        return await service.DeleteFavorite(userId, productId);
    }

    [HttpGet("Get Favorite by id")]
    public async Task<ApiResponse<FavoriteResponseDto>> GetFavorite(int id)
    {
        return await service.GetFavorite(id);
    }

    [HttpGet("By userId, productId")]
    public async Task<ApiResponse<bool>> IsFavorite(int userId, int productId)
    {
        return await service.IsFavorite(userId, productId);
    }

    [HttpGet("Count favorite by userId")]
    public async Task<ApiResponse<int>> GetFavoritesCount(int userId)
    {
        return await service.GetFavoritesCount(userId);
    }
}
