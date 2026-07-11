using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities.Sales;

public class OrderAddress : BaseEntity
{
    public Ulid OrderId { get; set; }

    public Order Order { get; set; } = default!;

    public AddressType AddressType { get; set; }

    public string FullName { get; set; } = default!;

    public string Line1 { get; set; } = default!;

    public string? Line2 { get; set; }

    public string City { get; set; } = default!;

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public string CountryCode { get; set; } = default!;

    public string? PhoneNumber { get; set; }
}
