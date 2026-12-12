using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClinicaVidaPlena.Domain.Entities;
using Microsoft.IdentityModel.Tokens;
namespace ClinicaVidaPlena.Api.Security;
public class TokenService(IConfiguration configuration)
{
    public const string Issuer = "ClinicaVidaPlena";
    public const string Audience = "ClinicaVidaPlena.Web";
    public string Create(Usuario user)
    {
        var claims = new[] { new Claim("sub", user.Id.ToString()), new Claim("role", user.Perfil.ToString()), new Claim("jti", Guid.NewGuid().ToString()) };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!));
        var token = new JwtSecurityToken(Issuer, Audience, claims, expires: DateTime.UtcNow.AddMinutes(30), signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
