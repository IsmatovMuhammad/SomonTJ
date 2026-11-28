using Domain.Entities;
using Domain.Filters;

namespace Domain.Interfaces;

public interface IUserRepository
{
    Task<bool> AddUser(User user);
    Task<bool> UpdateUser(User user);
    Task<bool> DeleteUser(int id);
    Task<User?> GetUser(int id);
    Task<(List<User> User, int TotalRecords)> GetUsers(UserFilter userFilter);
    Task<User?> GetUserByEmail(string email);
    Task<bool> EmailExists(string email);
    Task<(List<User> User, int TotalRecords)> SearchUsers(UserFilter userFilter, string name);
    Task<(List<User> User, int TotalRecords)> GetUsersByCity(UserFilter userFilter, int cityId);
    Task<bool> ChangeUserStatus(int id, bool isActive);
    Task<int> GetUsersCount();
}
