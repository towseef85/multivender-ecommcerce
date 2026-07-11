namespace ECommerce.Application.Common.Interfaces;

/// <summary>
/// Resolved once per request by Infrastructure's <c>VendorResolutionMiddleware</c> from the JWT
/// "vendor_id" claim.
/// </summary>
public interface IVendorProvider
{
    Ulid VendorId { get; }

    bool IsResolved { get; }

    void SetVendor(Ulid vendorId);
}
