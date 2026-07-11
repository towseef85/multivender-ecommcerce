using ECommerce.Application.Features.Products.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Products.Commands.UploadProductImage;

public sealed record UploadProductImageCommand(
    Ulid ProductId,
    Stream FileStream,
    string FileName,
    string ContentType) : ICommand<ProductImageDto>;
