using ECommerce.Application.Features.Auth.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Auth.Commands.VendorLogin;

public sealed record VendorLoginCommand(string Email, string Password) : ICommand<AuthResultDto>;
