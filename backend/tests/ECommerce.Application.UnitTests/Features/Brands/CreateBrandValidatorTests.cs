using AwesomeAssertions;
using ECommerce.Application.Features.Brands.Commands.CreateBrand;

namespace ECommerce.Application.UnitTests.Features.Brands;

public class CreateBrandValidatorTests
{
    private readonly CreateBrandValidator _validator = new();

    private static CreateBrandCommand ValidCommand() => new(
        Name: "Acme",
        Description: null,
        IsActive: true);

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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateBrandCommand.Name));
    }
}
