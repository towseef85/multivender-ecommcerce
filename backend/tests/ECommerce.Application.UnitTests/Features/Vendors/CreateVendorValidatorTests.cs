using AwesomeAssertions;
using ECommerce.Application.Features.Vendors.Commands.CreateVendor;

namespace ECommerce.Application.UnitTests.Features.Vendors;

public class CreateVendorValidatorTests
{
    private readonly CreateVendorValidator _validator = new();

    private static CreateVendorCommand ValidCommand() => new(
        Name: "Acme Supplies",
        Slug: "acme-supplies",
        LegalBusinessName: "Acme Supplies LLC",
        Email: "contact@acme.test",
        PhoneNumber: null,
        CountryCode: "US");

    [Fact]
    public void Valid_command_passes()
    {
        var result = _validator.Validate(ValidCommand());

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("Acme Supplies!")]
    [InlineData("ACME")]
    [InlineData("acme supplies")]
    public void Invalid_slug_format_fails(string slug)
    {
        var command = ValidCommand() with { Slug = slug };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateVendorCommand.Slug));
    }

    [Fact]
    public void Empty_name_fails()
    {
        var command = ValidCommand() with { Name = string.Empty };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateVendorCommand.Name));
    }

    [Fact]
    public void Invalid_email_fails()
    {
        var command = ValidCommand() with { Email = "not-an-email" };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateVendorCommand.Email));
    }
}
