using AwesomeAssertions;
using ECommerce.Application.Features.Brands.Commands.UpdateBrand;
using ECommerce.Application.UnitTests.Common;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Application.UnitTests.Features.Brands;

public class UpdateBrandHandlerTests
{
    [Fact]
    public async Task Renaming_to_another_brands_name_throws_conflict()
    {
        await using var context = TestAppDbContext.Create();

        var existing = new Brand { Id = Ulid.NewUlid(), Name = "Acme", IsActive = true };
        var toRename = new Brand { Id = Ulid.NewUlid(), Name = "Globex", IsActive = true };

        context.Brands.AddRange(existing, toRename);
        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new UpdateBrandHandler(context);
        var command = new UpdateBrandCommand(toRename.Id, "Acme", null, true);

        var act = () => handler.Handle(command, CancellationToken.None).AsTask();

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Renaming_to_own_current_name_succeeds()
    {
        await using var context = TestAppDbContext.Create();

        var brand = new Brand { Id = Ulid.NewUlid(), Name = "Acme", IsActive = true };
        context.Brands.Add(brand);
        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new UpdateBrandHandler(context);
        var command = new UpdateBrandCommand(brand.Id, "Acme", "Updated description", true);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Description.Should().Be("Updated description");
    }
}
