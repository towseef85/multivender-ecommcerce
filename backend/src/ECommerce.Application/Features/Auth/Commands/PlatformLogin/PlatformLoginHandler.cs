using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Auth.Dtos;
using ECommerce.Application.Features.Auth.Services;
using ECommerce.Domain.Entities.Auth;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Auth.Commands.PlatformLogin;

public sealed class PlatformLoginHandler : ICommandHandler<PlatformLoginCommand, AuthResultDto>
{
    private readonly IAppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AuthTokenIssuer _tokenIssuer;
    private readonly IClientInfo _clientInfo;

    public PlatformLoginHandler(
        IAppDbContext context, IPasswordHasher passwordHasher, AuthTokenIssuer tokenIssuer, IClientInfo clientInfo)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenIssuer = tokenIssuer;
        _clientInfo = clientInfo;
    }

    public async ValueTask<AuthResultDto> Handle(PlatformLoginCommand command, CancellationToken cancellationToken)
    {
        var user = await _context.PlatformUsers.FirstOrDefaultAsync(u => u.Email == command.Email, cancellationToken);

        if (user is null || !_passwordHasher.Verify(command.Password, user.PasswordHash))
        {
            await AuditAsync(command.Email, user?.Id, false, "Invalid email or password", cancellationToken);
            throw new UnauthorizedException("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            await AuditAsync(command.Email, user.Id, false, "User is inactive", cancellationToken);
            throw new UnauthorizedException("This account has been deactivated.");
        }

        user.LastLoginAt = DateTimeOffset.UtcNow;
        await AuditAsync(command.Email, user.Id, true, null, cancellationToken);

        return await _tokenIssuer.IssueForPlatformUserAsync(user, cancellationToken);
    }

    private async Task AuditAsync(string email, Ulid? userId, bool isSuccess, string? failureReason, CancellationToken ct)
    {
        _context.LoginAuditLogs.Add(new LoginAuditLog
        {
            UserType = UserType.Platform,
            UserId = userId,
            Email = email,
            IpAddress = _clientInfo.IpAddress,
            UserAgent = _clientInfo.UserAgent,
            IsSuccess = isSuccess,
            FailureReason = failureReason,
        });

        await _context.SaveChangesAsync(ct);
    }
}
