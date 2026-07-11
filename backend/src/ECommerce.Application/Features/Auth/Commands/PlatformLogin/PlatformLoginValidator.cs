using FluentValidation;

namespace ECommerce.Application.Features.Auth.Commands.PlatformLogin;

public sealed class PlatformLoginValidator : AbstractValidator<PlatformLoginCommand>
{
    public PlatformLoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}
