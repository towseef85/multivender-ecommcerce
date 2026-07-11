using FluentValidation;

namespace ECommerce.Application.Features.Vendors.Commands.RejectVendor;

public sealed class RejectVendorValidator : AbstractValidator<RejectVendorCommand>
{
    public RejectVendorValidator()
    {
        RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}
