using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ECommerce.Infrastructure.Persistence.Interceptors;

/// <summary>
/// Single interceptor handling every cross-cutting write concern for <see cref="BaseEntity"/> rows:
/// ULID assignment, vendor stamping, audit fields, and soft delete. Hard deletes never happen
/// through normal code paths — a Deleted entry is converted to Modified.
/// </summary>
public sealed class AuditableEntitySaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IVendorProvider _vendorProvider;
    private readonly ICurrentUser _currentUser;
    private readonly IDateTime _dateTime;

    public AuditableEntitySaveChangesInterceptor(
        IVendorProvider vendorProvider,
        ICurrentUser currentUser,
        IDateTime dateTime)
    {
        _vendorProvider = vendorProvider;
        _currentUser = currentUser;
        _dateTime = dateTime;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplyAuditRules(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditRules(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplyAuditRules(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var now = _dateTime.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries<BaseEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.Id == default)
                    {
                        entry.Entity.Id = Ulid.NewUlid();
                    }

                    if (entry.Entity.VendorId == default && _vendorProvider.IsResolved)
                    {
                        entry.Entity.VendorId = _vendorProvider.VendorId;
                    }

                    entry.Entity.CreatedAt = now;
                    entry.Entity.CreatedBy = _currentUser.UserId;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    entry.Entity.UpdatedBy = _currentUser.UserId;
                    break;

                case EntityState.Deleted:
                    ConvertToSoftDelete(entry, now);
                    break;
            }
        }

        // Platform-level master data has no VendorId and no soft delete — it just needs ULID
        // assignment and timestamps.
        foreach (var entry in context.ChangeTracker.Entries<PlatformEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    if (entry.Entity.Id == default)
                    {
                        entry.Entity.Id = Ulid.NewUlid();
                    }

                    entry.Entity.CreatedAt = now;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = now;
                    break;
            }
        }
    }

    private void ConvertToSoftDelete(EntityEntry<BaseEntity> entry, DateTimeOffset now)
    {
        entry.State = EntityState.Modified;
        entry.Entity.IsDeleted = true;
        entry.Entity.DeletedAt = now;
        entry.Entity.UpdatedAt = now;
        entry.Entity.UpdatedBy = _currentUser.UserId;
    }
}
