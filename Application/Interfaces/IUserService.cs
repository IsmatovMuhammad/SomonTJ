
using Application.DTOs.User;
using Application.Response;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IUserService
{
    Task<ApiResponse<bool>> AddUser(UserCreateDto user);
    Task<ApiResponse<bool>> UpdateUser(int id, UserUpdateDto user);
    Task<ApiResponse<bool>> DeleteUser(int id);
    Task<ApiResponse<UserResponseDto>> GetUser(int id);
    Task<PagedResult<List<UserResponseDto>>> GetUsers(UserFilter filter);
    Task<ApiResponse<UserResponseDto>> GetUserByEmail(string email);
    Task<ApiResponse<bool>> EmailExists(string email);
    Task<PagedResult<List<UserResponseDto>>> SearchUsers(UserFilter filter, string name);
    Task<PagedResult<List<UserResponseDto>>> GetUsersByCity(UserFilter filter, int cityId);
    Task<ApiResponse<bool>> ChangeUserStatus(int id, bool isActive);
    Task<ApiResponse<int>> GetUsersCount();
}
