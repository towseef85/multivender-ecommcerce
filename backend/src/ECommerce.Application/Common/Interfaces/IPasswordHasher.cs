namespace ECommerce.Application.Common.Interfaces;

/// <summary>Hashes/verifies user passwords (BCrypt).</summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
