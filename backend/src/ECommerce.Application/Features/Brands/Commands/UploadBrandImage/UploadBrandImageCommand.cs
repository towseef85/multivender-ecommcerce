using Mediator;

namespace ECommerce.Application.Features.Brands.Commands.UploadBrandImage;

public sealed record UploadBrandImageCommand(
    Ulid Id,
    Stream FileStream,
    string FileName,
    string ContentType) : ICommand<string>;
