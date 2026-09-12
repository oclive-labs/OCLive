using OCLive.Core.Common;

namespace OCLive.Core.Users;

public sealed class User : Entity
{
    private readonly List<PasswordCredential> _passwordCredentials = [];

    private User() { }

    private User(string username, string? email, UserStatus status)
        : base(Guid.CreateVersion7())
    {
        Username = ValidateUsername(username);
        Email = NormalizeEmail(email);
        Status = status;
    }

    public string Username { get; private set; } = null!;

    public string? Email { get; private set; }

    public DateTime? EmailVerifiedAt { get; private set; }

    public UserStatus Status { get; private set; }

    public DateTime? LastLoginAt { get; private set; }

    public IReadOnlyCollection<PasswordCredential> PasswordCredentials => _passwordCredentials;

    public static User Create(string username, string? email, UserStatus status)
    {
        return new User(username, email, status);
    }

    public void ChangeEmail(string? email)
    {
        Email = NormalizeEmail(email);
        EmailVerifiedAt = null;
    }

    public void VerifyEmail()
    {
        if (Email is null)
        {
            throw new InvalidOperationException("A user without an email cannot be verified.");
        }

        EmailVerifiedAt = DateTime.Now;
    }

    public void SetStatus(UserStatus status)
    {
        Status = status;
    }

    public void MarkLogin()
    {
        LastLoginAt = DateTime.Now;
    }

    public void SetPassword(string passwordHash, bool mustChangePassword = false)
    {
        foreach (var credential in _passwordCredentials.Where(credential => credential.IsCurrent))
        {
            credential.Retire();
        }

        _passwordCredentials.Add(PasswordCredential.Create(Id, passwordHash, mustChangePassword));
    }

    public void CompleteRequiredPasswordChange()
    {
        var currentCredential = GetCurrentPasswordCredential();
        if (currentCredential is null)
        {
            throw new InvalidOperationException(
                "The user does not have a current password credential."
            );
        }

        currentCredential.CompleteRequiredChange();
    }

    public PasswordCredential? GetCurrentPasswordCredential()
    {
        return _passwordCredentials.SingleOrDefault(credential => credential.IsCurrent);
    }

    private static string ValidateUsername(string username)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);

        var value = username.Trim();
        if (value.Length > 64)
        {
            throw new ArgumentException("Username cannot exceed 64 characters.", nameof(username));
        }

        return value;
    }

    private static string? NormalizeEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }

        var value = email.Trim();
        if (value.Length > 254)
        {
            throw new ArgumentException("Email cannot exceed 254 characters.", nameof(email));
        }

        return value;
    }
}
