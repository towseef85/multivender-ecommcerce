using ECommerce.Application.Common.Interfaces;

namespace ECommerce.Infrastructure.Services;

/// <summary>Scoped per-request. Populated by <c>VendorResolutionMiddleware</c> before any handler runs.</summary>
public sealed class VendorProvider : IVendorProvider
{
    private Ulid _vendorId;

    public Ulid VendorId => _vendorId;

    public bool IsResolved { get; private set; }

    public void SetVendor(Ulid vendorId)
    {
        _vendorId = vendorId;
        IsResolved = true;
    }
}
