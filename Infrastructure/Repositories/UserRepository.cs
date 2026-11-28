
using Domain.Entities;
using Domain.Filters;
using Domain.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository(DataBase dataBase) : IUserRepository
{
    private readonly DataBase data = dataBase;

    public async Task<bool> AddUser(User user)
    {
        await data.Users.AddAsync(user);

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<bool> UpdateUser(User user)
    {
        var upd = await data.Users
            .FirstOrDefaultAsync(x => x.Id == user.Id);

        if (upd == null)
            return false;

        upd.FullName = user.FullName;
        upd.Email = user.Email;
        upd.Phone = user.Phone;
        upd.CityId = user.CityId;

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteUser(int id)
    {
        var del = await data.Users
            .FirstOrDefaultAsync(x => x.Id == id);

        if (del == null)
            return false;

        data.Users.Remove(del);

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<User?> GetUser(int id)
    {
        return await data.Users.AsNoTracking()
        .Include(x => x.City).FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(List<User> User, int TotalRecords)>
        GetUsers(UserFilter userFilter)
    {
        IQueryable<User> users = data.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(userFilter.Search))
        {
            var search = userFilter.Search.Trim().ToLower();

            users = users.Where(x =>
                x.FullName.ToLower().Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(userFilter.Email))
        {
            var email = userFilter.Email.Trim().ToLower();

            users = users.Where(x =>
                x.Email.ToLower().Contains(email));
        }

        if (userFilter.CityId.HasValue)
        {
            users = users.Where(x =>
                x.CityId == userFilter.CityId.Value);
        }

        if (userFilter.IsActive.HasValue)
        {
            users = users.Where(x =>
                x.IsActive == userFilter.IsActive.Value);
        }

        var totalRecords = await users.CountAsync();

        var page = Math.Max(1, userFilter.Page);
        var pageSize = Math.Clamp(userFilter.PageSize, 1, 100);

        var result = await users.OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return (result, totalRecords);
    }

    public async Task<User?> GetUserByEmail(string email)
    {
        return await data.Users.AsNoTracking()
        .FirstOrDefaultAsync(x => x.Email.ToLower() == email.ToLower());
    }

    public async Task<bool> EmailExists(string email)
    {
        return await data.Users.AnyAsync(x => x.Email.ToLower() == email.ToLower());
    }

    public async Task<(List<User> User, int TotalRecords)>
        SearchUsers(UserFilter userFilter, string name)
    {
        IQueryable<User> users = data.Users
            .AsNoTracking()
            .Where(x => x.FullName.ToLower().Contains(name.ToLower()));

        var totalRecords = await users.CountAsync();

        var page = Math.Max(1, userFilter.Page);
        var pageSize = Math.Clamp(userFilter.PageSize, 1, 100);

        var result = await users
            .OrderByDescending(x => x.Id).Skip((page - 1) * pageSize)
            .Take(pageSize).ToListAsync();

        return (result, totalRecords);
    }

    public async Task<(List<User> User, int TotalRecords)>
        GetUsersByCity(UserFilter userFilter, int cityId)
    {
        IQueryable<User> users = data.Users
            .AsNoTracking()
            .Where(x => x.CityId == cityId);

        var totalRecords = await users.CountAsync();

        var page = Math.Max(1, userFilter.Page);
        var pageSize = Math.Clamp(userFilter.PageSize, 1, 100);

        var result = await users
        .OrderByDescending(x => x.Id).Skip((page - 1) * pageSize)
        .Take(pageSize).ToListAsync();

        return (result, totalRecords);
    }

    public async Task<bool> ChangeUserStatus(int id, bool isActive)
    {
        var user = await data.Users
            .FirstOrDefaultAsync(x => x.Id == id);

        if (user == null)
            return false;

        user.IsActive = isActive;

        return await data.SaveChangesAsync() > 0;
    }

    public async Task<int> GetUsersCount()
    {
        return await data.Users.CountAsync();
    }
}
