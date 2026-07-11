namespace ECommerce.Application.Common.Interfaces;

/// <summary>Request client metadata for login auditing and refresh-token records.</summary>
public interface IClientInfo
{
    string? IpAddress { get; }

    string? UserAgent { get; }
}
