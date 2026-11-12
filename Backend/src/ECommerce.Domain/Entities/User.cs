using ECommerce.Domain.ValueObjects;

namespace ECommerce.Domain.Entities;

//manejar roles
public enum UserRole
{
    Customer = 0,
    Admin = 1
}

public class User
{
    private User()
    {
    }

    private User(Guid id, string name, Email email, string? passwordHash, string? googleId, AuthProvider authProvider, UserRole role, bool emailVerified, bool receiveEmails)
    {
        Id = id;
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        GoogleId = googleId;
        AuthProvider = authProvider;
        Role = role;
        EmailVerified = emailVerified;
        ReceiveEmails = receiveEmails;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public string? PasswordHash { get; private set; }
    public string? GoogleId { get; private set; }
    public AuthProvider AuthProvider { get; }

    public bool EmailVerified { get; private set; }
    public bool ReceiveEmails { get; private set; }
    public string? EmailVerificationTokenHash { get; private set; }
    public DateTime? EmailVerificationTokenExpiresAt { get; private set; }

    //manejar roles, agregar rol de cliente a los creates
    public UserRole Role  { get; private set; }

    public static User CreateLocalUser(string name, Email email, string passwordHash, UserRole role = UserRole.Customer)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("User name cannot be null or empty.", nameof(name));

        if (name.Length > 100) throw new ArgumentException("User name cannot exceed 100 characters.", nameof(name));

        if (email == null) throw new ArgumentNullException(nameof(email), "Email cannot be null.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be null or empty.", nameof(passwordHash));

        return new User(Guid.NewGuid(), name, email, passwordHash, null, AuthProvider.Local, role, emailVerified: false, receiveEmails: true);
    }

    public static User CreateGoogleUser(string name, Email email, string googleId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("User name cannot be null or empty.", nameof(name));

        if (name.Length > 100) throw new ArgumentException("User name cannot exceed 100 characters.", nameof(name));

        if (email == null) throw new ArgumentNullException(nameof(email), "Email cannot be null.");

        if (string.IsNullOrWhiteSpace(googleId))
            throw new ArgumentException("Google ID cannot be null or empty.", nameof(googleId));

        return new User(Guid.NewGuid(), name, email, null, googleId, AuthProvider.Google, UserRole.Customer, emailVerified: true, receiveEmails: true);
    }

    public void UpdateProfile(string name, Email email)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("User name cannot be null or empty.", nameof(name));

        if (name.Length > 100) throw new ArgumentException("User name cannot exceed 100 characters.", nameof(name));

        if (email == null) throw new ArgumentNullException(nameof(email), "Email cannot be null.");

        Name = name;
        Email = email;
    }

    public void UpdatePassword(string passwordHash)
    {
        if (AuthProvider != AuthProvider.Local)
            throw new InvalidOperationException("Cannot update password for non-local authentication provider.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be null or empty.", nameof(passwordHash));

        PasswordHash = passwordHash;
    }

    public void LinkGoogleAccount(string googleId)
    {
        if (string.IsNullOrWhiteSpace(googleId))
            throw new ArgumentException("Google ID cannot be null or empty.", nameof(googleId));

        if (GoogleId is not null && GoogleId != googleId)
            throw new InvalidOperationException("A different Google account is already linked.");

        GoogleId = googleId;
    }

    public void SetEmailVerificationToken(string tokenHash, DateTime expiresAt)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
            throw new ArgumentException("Token hash cannot be null or empty.", nameof(tokenHash));

        EmailVerificationTokenHash = tokenHash;
        EmailVerificationTokenExpiresAt = expiresAt;
    }

    public bool HasValidEmailVerificationToken(string tokenHash, DateTime now)
    {
        return !EmailVerified
            && !string.IsNullOrWhiteSpace(EmailVerificationTokenHash)
            && EmailVerificationTokenHash == tokenHash
            && EmailVerificationTokenExpiresAt.HasValue
            && EmailVerificationTokenExpiresAt.Value > now;
    }

    public void MarkEmailVerified()
    {
        EmailVerified = true;
        EmailVerificationTokenHash = null;
        EmailVerificationTokenExpiresAt = null;
    }

    public void SetReceiveEmails(bool receiveEmails)
    {
        ReceiveEmails = receiveEmails;
    }
}