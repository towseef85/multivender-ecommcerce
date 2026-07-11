using ECommerce.Application.Features.Auth.Dtos;
using ECommerce.Domain.Enums;
using Mediator;

namespace ECommerce.Application.Features.Auth.Commands.RefreshAccessToken;

public sealed record RefreshAccessTokenCommand(string RefreshToken, UserType ExpectedUserType) : ICommand<AuthResultDto>;
