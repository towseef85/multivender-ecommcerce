using FluentValidation;

namespace ECommerce.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ShortDescription).MaximumLength(500);
        RuleFor(x => x.CategoryId).NotEqual(Ulid.Empty);
        RuleFor(x => x.BasePrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.BaseCost).GreaterThanOrEqualTo(0).When(x => x.BaseCost.HasValue);
        RuleFor(x => x.CompareAtPrice)
            .GreaterThan(x => x.BasePrice)
            .When(x => x.CompareAtPrice.HasValue)
            .WithMessage("Compare-at price must be greater than the base price.");
        RuleFor(x => x.SKU).MaximumLength(100);
        RuleFor(x => x.Barcode).MaximumLength(100);
    }
}
