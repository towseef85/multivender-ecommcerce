using AwesomeAssertions;
using ECommerce.Application.Features.Categories.Commands.DeleteCategory;
using ECommerce.Application.UnitTests.Common;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Application.UnitTests.Features.Categories;

public class DeleteCategoryHandlerTests
{
    [Fact]
    public async Task Category_with_children_cannot_be_deleted()
    {
        await using var context = TestAppDbContext.Create();

        var parent = new Category { Id = Ulid.NewUlid(), Name = "Parent", IsActive = true };
        var child = new Category { Id = Ulid.NewUlid(), Name = "Child", ParentCategoryId = parent.Id, IsActive = true };

        context.Categories.AddRange(parent, child);
        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new DeleteCategoryHandler(context);

        var act = () => handler.Handle(new DeleteCategoryCommand(parent.Id), CancellationToken.None).AsTask();

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Category_with_products_cannot_be_deleted()
    {
        await using var context = TestAppDbContext.Create();

        var category = new Category { Id = Ulid.NewUlid(), Name = "Category", IsActive = true };
        var product = new Product { Id = Ulid.NewUlid(), Name = "Product", CategoryId = category.Id, BasePrice = 10m };

        context.Categories.Add(category);
        context.Products.Add(product);
        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new DeleteCategoryHandler(context);

        var act = () => handler.Handle(new DeleteCategoryCommand(category.Id), CancellationToken.None).AsTask();

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Category_without_children_or_products_is_deleted()
    {
        await using var context = TestAppDbContext.Create();

        var category = new Category { Id = Ulid.NewUlid(), Name = "Category", IsActive = true };
        context.Categories.Add(category);
        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new DeleteCategoryHandler(context);
        await handler.Handle(new DeleteCategoryCommand(category.Id), CancellationToken.None);

        context.Categories.Should().BeEmpty();
    }
}
