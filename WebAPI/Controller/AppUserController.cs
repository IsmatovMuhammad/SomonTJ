using Application.DTOs.AppUser;
using Application.Responses;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace WebAPI.Controller;

[ApiController]
[Route("api/[controller]")]

public class AppUserController : ControllerBase
{
    private readonly TokenService tokenService;
    private readonly DataBase data;
    public AppUserController(TokenService service, DataBase dataBase)
    {
        tokenService = service;
        data = dataBase;
    }

    [HttpPost("Register")]
    public async Task<IActionResult> Register(AppUserRequest user)
    {
        var register = await tokenService.RegisterAsync(user.Id, user.Name);
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Login(AppUserRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.Name) ||
        string.IsNullOrWhiteSpace(request.Password))
        return BadRequest(new {message = "Username и Password обязательны"});

        var us = await data.AppUsers.FirstOrDefaultAsync(u => u.Name == request.Name);
        if(us is null)
        {
            return Unauthorized(new { message = "Неверное имя пользователя или пароль"});
        }

        var result = passwordHasher.VerifyHashedPassword(us, us.PasswordHash, request.Password);
        if(result == PasswordVerificationResult.Failed)
            return Unauthorized(new {message = "Неверное имя пользователя или пароль"});

        var token = tokenService.CreateToken(us);
        return Ok(new AppUserResponse(){Token = token});
    }

    [Authorize]
    [HttpPost("Logout")]
    public IActionResult Logout()
    {
        return Ok(new { message = "Вы вышли из системы. Удалите токен на клиенте."});
    }
}