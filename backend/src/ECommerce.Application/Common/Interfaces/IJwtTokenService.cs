using ECommerce.Domain.Enums;

namespace ECommerce.Application.Common.Interfaces;

/// <summary>Everything the access token carries.</summary>
public sealed record AccessTokenRequest(
    Ulid UserId,
    string Email,
    string FullName,
    UserType UserType,
    Ulid? VendorId,
    string? VendorSlug,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);

public interface IJwtTokenService
{
    string GenerateAccessToken(AccessTokenRequest request);

    /// <summary>Cryptographically random opaque refresh token (returned to the client once, never stored raw).</summary>
    string GenerateRefreshTokenValue();

    /// <summary>SHA-256 hash used to persist/look up refresh tokens — the raw value never touches the database.</summary>
    string HashRefreshToken(string refreshToken);

    int AccessTokenMinutes { get; }

    int RefreshTokenDays { get; }
}
