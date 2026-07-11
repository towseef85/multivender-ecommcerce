using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Auth.Dtos;
using ECommerce.Application.Features.Auth.Services;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Auth.Commands.RefreshAccessToken;

public sealed class RefreshAccessTokenHandler : ICommandHandler<RefreshAccessTokenCommand, AuthResultDto>
{
    private readonly IAppDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly AuthTokenIssuer _tokenIssuer;

    public RefreshAccessTokenHandler(IAppDbContext context, IJwtTokenService jwtTokenService, AuthTokenIssuer tokenIssuer)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
        _tokenIssuer = tokenIssuer;
    }

    public async ValueTask<AuthResultDto> Handle(RefreshAccessTokenCommand command, CancellationToken cancellationToken)
    {
        var tokenHash = _jwtTokenService.HashRefreshToken(command.RefreshToken);
        var now = DateTimeOffset.UtcNow;

        var storedToken = await _context.RefreshTokens.FirstOrDefaultAsync(
            t => t.TokenHash == tokenHash
                 && t.UserType == command.ExpectedUserType
                 && t.RevokedAt == null
                 && t.ExpiresAt > now,
            cancellationToken)
            ?? throw new UnauthorizedException("Invalid or expired refresh token.");

        // Rotate: the old token is single-use.
        storedToken.RevokedAt = now;

        if (command.ExpectedUserType == UserType.Platform)
        {
            var user = await _context.PlatformUsers
                .FirstOrDefaultAsync(u => u.Id == storedToken.UserId && u.IsActive, cancellationToken)
                ?? throw new UnauthorizedException("This account is no longer active.");

            return await _tokenIssuer.IssueForPlatformUserAsync(user, cancellationToken);
        }

        var vendorUser = await _context.VendorUsers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                u => u.Id == storedToken.UserId && u.VendorId == storedToken.VendorId && u.IsActive && !u.IsDeleted,
                cancellationToken)
            ?? throw new UnauthorizedException("This account is no longer active.");

        var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.Id == vendorUser.VendorId, cancellationToken)
            ?? throw new UnauthorizedException("This vendor no longer exists.");

        if (!vendor.IsActive || vendor.Status is VendorStatus.Suspended or VendorStatus.Rejected)
        {
            throw new UnauthorizedException("Your vendor account is not active. Please contact support.");
        }

        return await _tokenIssuer.IssueForVendorUserAsync(vendorUser, vendor, cancellationToken);
    }
}
