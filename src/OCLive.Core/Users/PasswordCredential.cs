using OCLive.Core.Common;

namespace OCLive.Core.Users;

public sealed class PasswordCredential : Entity
{
    private PasswordCredential() { }

    private PasswordCredential(Guid userId, string passwordHash, bool mustChangePassword)
        : base(Guid.CreateVersion7())
    {
        UserId = userId;
        PasswordHash = ValidatePasswordHash(passwordHash);
        MustChangePassword = mustChangePassword;
        IsCurrent = true;
    }

    public Guid UserId { get; private set; }

    public string PasswordHash { get; private set; } = null!;

    public DateTime PasswordChangedAt { get; private set; }

    public bool MustChangePassword { get; private set; }

    public bool IsCurrent { get; private set; }

    public User User { get; private set; } = null!;

    internal static PasswordCredential Create(
        Guid userId,
        string passwordHash,
        bool mustChangePassword = false
    )
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("User ID cannot be empty.", nameof(userId));
        }

        return new PasswordCredential(userId, passwordHash, mustChangePassword);
    }

    internal void Retire()
    {
        IsCurrent = false;
    }

    internal void CompleteRequiredChange()
    {
        MustChangePassword = false;
    }

    private static string ValidatePasswordHash(string passwordHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);

        if (passwordHash.Length > 512)
        {
            throw new ArgumentException(
                "Password hash cannot exceed 512 characters.",
                nameof(passwordHash)
            );
        }

        return passwordHash;
    }
}
