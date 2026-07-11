using ECommerce.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ECommerce.Infrastructure.Services;

/// <summary>Resolves an entity's stored relative image URL (e.g. "/uploads/brands/x.png") to an absolute one.</summary>
public sealed class ImageUrlResolver : IImageUrlResolver
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ImageUrlResolver(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? Resolve(string? relativeUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl))
        {
            return relativeUrl;
        }

        if (relativeUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            relativeUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return relativeUrl;
        }

        var request = _httpContextAccessor.HttpContext?.Request;
        if (request is null)
        {
            return relativeUrl;
        }

        return $"{request.Scheme}://{request.Host}{relativeUrl}";
    }
}
