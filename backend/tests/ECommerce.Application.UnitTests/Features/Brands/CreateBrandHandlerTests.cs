using AwesomeAssertions;
using ECommerce.Application.Features.Brands.Commands.CreateBrand;
using ECommerce.Application.UnitTests.Common;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Application.UnitTests.Features.Brands;

public class CreateBrandHandlerTests
{
    [Fact]
    public async Task Duplicate_name_throws_conflict()
    {
        await using var context = TestAppDbContext.Create();

        context.Brands.Add(new Brand { Id = Ulid.NewUlid(), Name = "Acme", IsActive = true });
        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new CreateBrandHandler(context);
        var command = new CreateBrandCommand("Acme", null, true);

        var act = () => handler.Handle(command, CancellationToken.None).AsTask();

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Unique_name_creates_brand()
    {
        await using var context = TestAppDbContext.Create();

        var handler = new CreateBrandHandler(context);
        var command = new CreateBrandCommand("Acme", null, true);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Name.Should().Be("Acme");
        context.Brands.Should().ContainSingle();
    }
}
