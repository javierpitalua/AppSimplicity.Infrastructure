using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualBasic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.Security;

public interface ITokenGenerator
{
    string Generate(TokenGenerationRequest request, TokenGenerationSettings settings, CancellationToken ct);
}

public class TokenGenerator : ITokenGenerator
{
    public string Generate(TokenGenerationRequest request, TokenGenerationSettings settings, CancellationToken ct)
    {
        var claims = request.Claims.Select(kvp => new Claim(kvp.Key, kvp.Value)).ToArray();

        var secretKey = settings.Key;
        var issuer = settings.Issuer;
        var audience = settings.Audience;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Use UTC for token times to avoid timezone/clock issues
        var now = DateTime.UtcNow;

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: now,
            expires: settings.ExpirationDate, 
            signingCredentials: creds);

        var strToken = new JwtSecurityTokenHandler().WriteToken(token);

        return strToken;
    }

}

public class TokenGenerationRequest
{
    public Dictionary<string, string> Claims { get; set; }
}

public class TokenGenerationSettings
{
    public string Key { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }

    public DateTime ExpirationDate { get; set; } = DateTime.UtcNow.AddDays(1);
}