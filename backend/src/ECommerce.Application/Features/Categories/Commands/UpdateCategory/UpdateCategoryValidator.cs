using FluentValidation;

namespace ECommerce.Application.Features.Categories.Commands.UpdateCategory;

public sealed class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand>
{
    public UpdateCategoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ParentCategoryId)
            .NotEqual(x => x.Id)
            .When(x => x.ParentCategoryId.HasValue)
            .WithMessage("A category cannot be its own parent.");
    }
}
