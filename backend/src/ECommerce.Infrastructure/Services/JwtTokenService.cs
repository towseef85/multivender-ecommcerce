using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ECommerce.Application.Common.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Infrastructure.Services;

public sealed class JwtSettings
{
    public string Issuer { get; set; } = "ECommerce";

    public string Audience { get; set; } = "ECommerce";

    public string SecretKey { get; set; } = default!;

    public int AccessTokenMinutes { get; set; } = 60;

    public int RefreshTokenDays { get; set; } = 7;
}

/// <summary>Claim type names shared between token generation here and validation/middleware in the Api project.</summary>
public static class AppClaimTypes
{
    public const string UserType = "userType";
    public const string VendorId = "vendor_id";
    public const string VendorSlug = "vendor_slug";
    public const string Permission = "permission";
}

public sealed class JwtTokenService : IJwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(IOptions<JwtSettings> options)
    {
        _settings = options.Value;
    }

    public int AccessTokenMinutes => _settings.AccessTokenMinutes;

    public int RefreshTokenDays => _settings.RefreshTokenDays;

    public string GenerateAccessToken(AccessTokenRequest request)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, request.UserId.ToString()),
            new(JwtRegisteredClaimNames.Email, request.Email),
            new(JwtRegisteredClaimNames.Name, request.FullName),
            new(AppClaimTypes.UserType, request.UserType.ToString()),
        };

        if (request.VendorId.HasValue)
        {
            claims.Add(new Claim(AppClaimTypes.VendorId, request.VendorId.Value.ToString()));
        }

        if (!string.IsNullOrEmpty(request.VendorSlug))
        {
            claims.Add(new Claim(AppClaimTypes.VendorSlug, request.VendorSlug));
        }

        claims.AddRange(request.Roles.Select(role => new Claim(ClaimTypes.Role, role)));
        claims.AddRange(request.Permissions.Select(permission => new Claim(AppClaimTypes.Permission, permission)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_settings.AccessTokenMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshTokenValue() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    public string HashRefreshToken(string refreshToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
}
