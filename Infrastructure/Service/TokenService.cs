
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Service;

public class TokenService(IConfiguration configuration)
{
    private readonly IConfiguration config = configuration;

    public string CreateToken(int userId, string name)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, name)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(config["TokenKey"]!)
        );

        var creds = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha512Signature
        );

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(
                int.Parse(config["Jwt:ExpireMinutes"]!)),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
