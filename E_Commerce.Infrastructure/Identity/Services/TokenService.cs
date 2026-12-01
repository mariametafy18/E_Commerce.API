using E_Commerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;

namespace E_Commerce.Infrastructure.Identity.Services;

public class TokenService : ITokenService
{
    private readonly JwtSettings jwtSettings;

    public TokenService(IOptions<JwtSettings> options)
    {
        jwtSettings = options.Value;
    }
    public string CreateToken(string userId, string email, string userName, IReadOnlyList<string> roles)
    {
        // Claims
        var claims = new List<Claim>()
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Name, userName),
        };

        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var secKey = jwtSettings.SecretKey;
        if (string.IsNullOrEmpty(secKey))
            throw new InvalidOperationException("Jwt Secret Key is missing");
        
        if (secKey.Length < 32)
            throw new InvalidOperationException("Jwt Secret Key is too short");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secKey));
       
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtSettings.Issure,
            audience: jwtSettings.Audience,
            claims: claims,
            expires: DateTime.Now.AddMinutes(jwtSettings.ExpirationMinutes),
            signingCredentials: credentials);
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public class JwtSettings
    {
        public string SecretKey { get; set; } = default!;
        public string Issure { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationMinutes { get; set; }
    }
}
