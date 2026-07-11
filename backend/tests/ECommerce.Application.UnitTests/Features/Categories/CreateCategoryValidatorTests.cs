using AwesomeAssertions;
using ECommerce.Application.Features.Categories.Commands.CreateCategory;

namespace ECommerce.Application.UnitTests.Features.Categories;

public class CreateCategoryValidatorTests
{
    private readonly CreateCategoryValidator _validator = new();

    private static CreateCategoryCommand ValidCommand() => new(
        Name: "Electronics",
        Description: null,
        ParentCategoryId: null,
        IsActive: true,
        SortOrder: 0);

    [Fact]
    public void Valid_command_passes()
    {
        var result = _validator.Validate(ValidCommand());

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Empty_name_fails()
    {
        var command = ValidCommand() with { Name = string.Empty };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateCategoryCommand.Name));
    }

    [Fact]
    public void Negative_sort_order_fails()
    {
        var command = ValidCommand() with { SortOrder = -1 };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateCategoryCommand.SortOrder));
    }
}
