using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Auth.Dtos;
using ECommerce.Application.Features.Auth.Services;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Auth.Queries.GetPlatformMe;

public sealed class GetPlatformMeHandler : IQueryHandler<GetPlatformMeQuery, AuthUserDto>
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly AuthTokenIssuer _tokenIssuer;

    public GetPlatformMeHandler(IAppDbContext context, ICurrentUser currentUser, AuthTokenIssuer tokenIssuer)
    {
        _context = context;
        _currentUser = currentUser;
        _tokenIssuer = tokenIssuer;
    }

    public async ValueTask<AuthUserDto> Handle(GetPlatformMeQuery query, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null || !Ulid.TryParse(_currentUser.UserId, out var userId))
        {
            throw new UnauthorizedException("Not authenticated.");
        }

        var user = await _context.PlatformUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, cancellationToken)
            ?? throw new UnauthorizedException("This account is no longer active.");

        var (roles, permissions) = await _tokenIssuer.LoadPlatformRolesAndPermissionsAsync(user.Id, cancellationToken);

        return new AuthUserDto(
            user.Id, user.FullName, user.Email, UserType.Platform.ToString(),
            null, null, null, roles, permissions);
    }
}
