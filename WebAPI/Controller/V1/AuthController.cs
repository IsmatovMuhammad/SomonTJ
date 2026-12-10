using System.Net;
using Application.DTOs;
using Application.DTOs.AppUser;
using Application.DTOs.AuthService;
using Application.Email;
using Infrastructure.Identity;
using Infrastructure.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Ocsp;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class AuthController(
    UserManager<AppUser> user,
    SignInManager<AppUser> manager,
    TokenService tokenService,
    AuthService authService,
    IConfiguration _configuration,
    SmtpEmailSender _smptEmailSender) : ControllerBase
{
    private readonly UserManager<AppUser> userManager = user;
    private readonly SignInManager<AppUser> signInManager = manager;
    private readonly TokenService service = tokenService;
    private readonly IConfiguration configuration = _configuration;
    private readonly SmtpEmailSender smptEmailSender = _smptEmailSender;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] AuthRequest request)
    {
        var appUser = new AppUser 
        { 
            UserName = request.Email,
            Email = request.Email,
            FullName = request.Name
        };
        var res = await userManager.CreateAsync(appUser, request.Password);
        return res.Succeeded
               ? Ok(new {message = "Пользователь успешно зарегистрирован."})
               : BadRequest(res.Errors);
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthRequest request)
    {
        var res = await userManager.FindByEmailAsync(request.Email);
        if (res == null)
        {
            return Unauthorized();
        }

        var isValid = await userManager.CheckPasswordAsync(res, request.Password);

        if (!isValid)
        {
            return Unauthorized();
        }

        var roles = await userManager.GetRolesAsync(res);
        var token = service.CreateToken(res, roles);

        return Ok(new AuthResponse{Token = token});
    }


    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return Ok(new { message = "Вы вышли из системы. Удалите токен на клиенте." });
    }


    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        var user = await userManager.FindByEmailAsync(dto.Email);
        
        if(user is null)
        {
            return Ok("If that email exists, a reset link has been sent");
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);

        var encoded = WebUtility.UrlEncode(token);
        var frontendBaseUrl = configuration["AppSetting:FrontendBaseUrl"];

        var resetLink = $"{frontendBaseUrl}/reset-password?email = {dto.Email} & token = {encoded}";

        var subject = "Баркарор кардани парол";
        var message = $"Барои барқарор кардани пароли худ ба ин линк гузаред: <a href='{resetLink}'>Тартиб додани пароли нав</a>";
        
        await smptEmailSender.SendEmailAsync(dto.Email, subject, message);

        return Ok(new { message = "Линки барқарорсозии парол ба почтаи шумо фиристода шуд.", debugLink = resetLink });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        var user = await userManager.FindByNameAsync(dto.Name);

        if(user is null)
        {
            return BadRequest("Invalid request");
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var result = await userManager.ResetPasswordAsync(user, token, dto.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        return Ok("Password has been reset secceesfully");
    }
}