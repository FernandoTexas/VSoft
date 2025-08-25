using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using API.Domain.Entities;
using Application.Interfaces.Services;

namespace Application.Services
{
    public class JwtTokenService(IOptions<JwtOptions> opt) : IJwtTokenService
    {
        private readonly JwtOptions _opt = opt.Value;

        public string Generate(AppUser user)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName ?? string.Empty)
            };
            
            var keyString = string.IsNullOrWhiteSpace(_opt.Key) ? "chavetesteVsoft" : _opt.Key;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _opt.Issuer,
                audience: _opt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(_opt.ExpirationHours),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
