using ECommerce.Application.Features.Auth.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Auth.Queries.GetPlatformMe;

public sealed record GetPlatformMeQuery : IQuery<AuthUserDto>;
