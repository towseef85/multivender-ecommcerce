using AwesomeAssertions;
using ECommerce.Application.Features.Categories.Commands.UpdateCategory;

namespace ECommerce.Application.UnitTests.Features.Categories;

public class UpdateCategoryValidatorTests
{
    private readonly UpdateCategoryValidator _validator = new();

    private static UpdateCategoryCommand ValidCommand() => new(
        Id: Ulid.NewUlid(),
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
    public void Self_as_parent_fails()
    {
        var id = Ulid.NewUlid();
        var command = ValidCommand() with { Id = id, ParentCategoryId = id };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateCategoryCommand.ParentCategoryId));
    }
}
