using Microsoft.AspNetCore.Identity;
using ResolveAI.Application.Interfaces.Security;

namespace ResolveAI.Infrastructure.Security;

public class PasswordHasherService : IPasswordHasher
{
    private readonly PasswordHasher<object> _hasher = new();

    private static readonly object Context = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(Context, password);
    }

    public bool Verify(
        string passwordHash,
        string password)
    {
        var result = _hasher.VerifyHashedPassword(
            Context,
            passwordHash,
            password);

        return result != PasswordVerificationResult.Failed;
    }
}