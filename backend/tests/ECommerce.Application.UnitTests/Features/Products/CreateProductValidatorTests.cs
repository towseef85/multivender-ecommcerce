using AwesomeAssertions;
using ECommerce.Application.Features.Products.Commands.CreateProduct;
using ECommerce.Domain.Enums;

namespace ECommerce.Application.UnitTests.Features.Products;

public class CreateProductValidatorTests
{
    private readonly CreateProductValidator _validator = new();

    private static CreateProductCommand ValidCommand() => new(
        Name: "Test Product",
        Description: null,
        ShortDescription: null,
        CategoryId: Ulid.NewUlid(),
        BrandId: null,
        BaseCost: 10m,
        BasePrice: 20m,
        CompareAtPrice: null,
        IsActive: true,
        IsFeatured: false,
        HasVariants: false,
        SKU: "SKU-1",
        Barcode: null,
        Status: ProductStatus.Active);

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
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProductCommand.Name));
    }

    [Fact]
    public void Empty_category_id_fails()
    {
        var command = ValidCommand() with { CategoryId = Ulid.Empty };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProductCommand.CategoryId));
    }

    [Fact]
    public void CompareAtPrice_lower_than_BasePrice_fails()
    {
        var command = ValidCommand() with { BasePrice = 50m, CompareAtPrice = 10m };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProductCommand.CompareAtPrice));
    }

    [Fact]
    public void Negative_base_price_fails()
    {
        var command = ValidCommand() with { BasePrice = -1m };

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateProductCommand.BasePrice));
    }
}
