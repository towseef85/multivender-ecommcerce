using Mediator;

namespace ECommerce.Application.Features.Categories.Commands.UploadCategoryImage;

public sealed record UploadCategoryImageCommand(
    Ulid Id,
    Stream FileStream,
    string FileName,
    string ContentType) : ICommand<string>;
