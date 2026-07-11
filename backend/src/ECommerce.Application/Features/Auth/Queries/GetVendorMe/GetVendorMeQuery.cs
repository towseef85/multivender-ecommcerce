using ECommerce.Application.Features.Auth.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Auth.Queries.GetVendorMe;

public sealed record GetVendorMeQuery : IQuery<AuthUserDto>;
