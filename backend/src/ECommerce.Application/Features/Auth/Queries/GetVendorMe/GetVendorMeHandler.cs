using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Auth.Dtos;
using ECommerce.Application.Features.Auth.Services;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Auth.Queries.GetVendorMe;

public sealed class GetVendorMeHandler : IQueryHandler<GetVendorMeQuery, AuthUserDto>
{
    private readonly IAppDbContext _context;
    private readonly ICurrentUser _currentUser;
    private readonly IVendorProvider _vendorProvider;
    private readonly AuthTokenIssuer _tokenIssuer;

    public GetVendorMeHandler(
        IAppDbContext context, ICurrentUser currentUser, IVendorProvider vendorProvider, AuthTokenIssuer tokenIssuer)
    {
        _context = context;
        _currentUser = currentUser;
        _vendorProvider = vendorProvider;
        _tokenIssuer = tokenIssuer;
    }

    public async ValueTask<AuthUserDto> Handle(GetVendorMeQuery query, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null || !Ulid.TryParse(_currentUser.UserId, out var userId))
        {
            throw new UnauthorizedException("Not authenticated.");
        }

        var user = await _context.VendorUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId && u.VendorId == _vendorProvider.VendorId && u.IsActive, cancellationToken)
            ?? throw new UnauthorizedException("This account is no longer active.");

        var vendor = await _context.Vendors.AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == user.VendorId, cancellationToken)
            ?? throw new UnauthorizedException("This vendor no longer exists.");

        var (roles, permissions) = await _tokenIssuer.LoadVendorRolesAndPermissionsAsync(user, cancellationToken);

        return new AuthUserDto(
            user.Id, user.FullName, user.Email, Domain.Enums.UserType.Vendor.ToString(),
            vendor.Id, vendor.Slug, vendor.Status.ToString(), roles, permissions);
    }
}
