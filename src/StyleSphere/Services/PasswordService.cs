using Microsoft.AspNetCore.Identity;
using StyleSphere.Models;

namespace StyleSphere.Services;

public class PasswordService(IPasswordHasher<User> hasher)
{
    public const int MinimumLength = 6;

    private static readonly User Nobody = new();
    private readonly Lazy<string> _unusedHash = new(() => hasher.HashPassword(Nobody, Guid.NewGuid().ToString()));

    public string Hash(string password) => hasher.HashPassword(Nobody, password);

    // An unknown email still costs one hash check, so the response time does not
    // tell anyone which emails have an account.
    public bool Matches(User? user, string password)
    {
        var result = hasher.VerifyHashedPassword(Nobody, user?.Password ?? _unusedHash.Value, password);
        return user is not null && result != PasswordVerificationResult.Failed;
    }

    public static string? Check(string? password) => string.IsNullOrEmpty(password) || password.Length < MinimumLength
        ? $"Password must be at least {MinimumLength} characters long."
        : null;
}
