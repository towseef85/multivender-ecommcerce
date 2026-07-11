using ECommerce.Application.Features.Auth.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Auth.Commands.PlatformLogin;

public sealed record PlatformLoginCommand(string Email, string Password) : ICommand<AuthResultDto>;
