using ECommerce.Application.Features.Vendors.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Vendors.Commands.RejectVendor;

public sealed record RejectVendorCommand(Ulid Id, string Reason) : ICommand<VendorDto>;
