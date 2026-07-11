using ECommerce.Application.Features.Vendors.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Vendors.Commands.ApproveVendor;

public sealed record ApproveVendorCommand(Ulid Id) : ICommand<VendorDto>;
