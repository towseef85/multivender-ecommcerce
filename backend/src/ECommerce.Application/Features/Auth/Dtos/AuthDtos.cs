namespace ECommerce.Application.Features.Auth.Dtos;

/// <summary>
/// The authenticated identity returned by login/refresh/me. <c>Permissions</c> may contain the
/// single wildcard <c>"*"</c> for full-access roles (SUPER_ADMIN, VENDOR_OWNER) — frontends must
/// treat it as "allow everything".
/// </summary>
public sealed record AuthUserDto(
    Ulid Id,
    string FullName,
    string Email,
    string UserType,
    Ulid? VendorId,
    string? VendorSlug,
    string? VendorStatus,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);

public sealed record AuthResultDto(
    string AccessToken,
    string RefreshToken,
    int ExpiresInMinutes,
    AuthUserDto User);
