using AwesomeAssertions;
using ECommerce.Application.Features.Categories.Commands.UpdateCategory;
using ECommerce.Application.UnitTests.Common;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;

namespace ECommerce.Application.UnitTests.Features.Categories;

public class UpdateCategoryHandlerTests
{
    [Fact]
    public async Task Reparenting_under_own_descendant_throws_conflict()
    {
        await using var context = TestAppDbContext.Create();

        var root = new Category { Id = Ulid.NewUlid(), Name = "Root", IsActive = true };
        var child = new Category { Id = Ulid.NewUlid(), Name = "Child", ParentCategoryId = root.Id, IsActive = true };
        var grandchild = new Category { Id = Ulid.NewUlid(), Name = "Grandchild", ParentCategoryId = child.Id, IsActive = true };

        context.Categories.AddRange(root, child, grandchild);
        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new UpdateCategoryHandler(context);

        // Re-parenting Root under its own grandchild would create a cycle.
        var command = new UpdateCategoryCommand(root.Id, root.Name, null, grandchild.Id, true, 0);

        var act = () => handler.Handle(command, CancellationToken.None).AsTask();

        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Reparenting_under_a_valid_parent_succeeds()
    {
        await using var context = TestAppDbContext.Create();

        var categoryA = new Category { Id = Ulid.NewUlid(), Name = "A", IsActive = true };
        var categoryB = new Category { Id = Ulid.NewUlid(), Name = "B", IsActive = true };

        context.Categories.AddRange(categoryA, categoryB);
        await context.SaveChangesAsync(CancellationToken.None);

        var handler = new UpdateCategoryHandler(context);
        var command = new UpdateCategoryCommand(categoryA.Id, categoryA.Name, null, categoryB.Id, true, 0);

        var result = await handler.Handle(command, CancellationToken.None);

        result.ParentCategoryId.Should().Be(categoryB.Id);
    }
}
