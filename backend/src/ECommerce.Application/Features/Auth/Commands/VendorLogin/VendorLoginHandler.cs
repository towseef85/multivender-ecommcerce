using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Auth.Dtos;
using ECommerce.Application.Features.Auth.Services;
using ECommerce.Domain.Entities.Auth;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Auth.Commands.VendorLogin;

public sealed class VendorLoginHandler : ICommandHandler<VendorLoginCommand, AuthResultDto>
{
    private readonly IAppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AuthTokenIssuer _tokenIssuer;
    private readonly IClientInfo _clientInfo;

    public VendorLoginHandler(
        IAppDbContext context, IPasswordHasher passwordHasher, AuthTokenIssuer tokenIssuer, IClientInfo clientInfo)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenIssuer = tokenIssuer;
        _clientInfo = clientInfo;
    }

    public async ValueTask<AuthResultDto> Handle(VendorLoginCommand command, CancellationToken cancellationToken)
    {
        // Login runs before a vendor context is resolved, so the global vendor query filter would
        // silently match nothing — this is the one legitimate use of IgnoreQueryFilters here.
        var user = await _context.VendorUsers
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == command.Email && !u.IsDeleted, cancellationToken);

        if (user is null || !_passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            await AuditAsync(command.Email, user?.Id, user?.VendorId, false, "Invalid email or password", cancellationToken);
            throw new UnauthorizedException("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            await AuditAsync(command.Email, user.Id, user.VendorId, false, "User is inactive", cancellationToken);
            throw new UnauthorizedException("This account has been deactivated.");
        }

        var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.Id == user.VendorId, cancellationToken)
            ?? throw new UnauthorizedException("This vendor no longer exists.");

        if (!vendor.IsActive || vendor.Status is Domain.Enums.VendorStatus.Suspended or Domain.Enums.VendorStatus.Rejected)
        {
            await AuditAsync(command.Email, user.Id, user.VendorId, false, "Vendor is not active", cancellationToken);
            throw new UnauthorizedException("Your vendor account is not active. Please contact support.");
        }

        user.LastLoginAt = DateTimeOffset.UtcNow;
        await AuditAsync(command.Email, user.Id, user.VendorId, true, null, cancellationToken);

        return await _tokenIssuer.IssueForVendorUserAsync(user, vendor, cancellationToken);
    }

    private async Task AuditAsync(
        string email, Ulid? userId, Ulid? vendorId, bool isSuccess, string? failureReason, CancellationToken ct)
    {
        _context.LoginAuditLogs.Add(new LoginAuditLog
        {
            UserType = UserType.Vendor,
            UserId = userId,
            VendorId = vendorId,
            Email = email,
            IpAddress = _clientInfo.IpAddress,
            UserAgent = _clientInfo.UserAgent,
            IsSuccess = isSuccess,
            FailureReason = failureReason,
        });

        await _context.SaveChangesAsync(ct);
    }
}
