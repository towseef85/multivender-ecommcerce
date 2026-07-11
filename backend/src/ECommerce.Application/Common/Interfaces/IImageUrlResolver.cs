namespace ECommerce.Application.Common.Interfaces;

/// <summary>Resolves a relative image URL (as stored on the entity) to an absolute one for API responses.</summary>
public interface IImageUrlResolver
{
    string? Resolve(string? relativeUrl);
}
