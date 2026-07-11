using FluentValidation;

namespace ECommerce.Application.Features.Auth.Commands.VendorLogin;

public sealed class VendorLoginValidator : AbstractValidator<VendorLoginCommand>
{
    public VendorLoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}
