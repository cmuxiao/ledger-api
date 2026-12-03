namespace Ledger.Domain;

public enum UserRole { User, Admin }

public sealed class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = default!;
    public string PasswordHash { get; private set; } = default!;
    public UserRole Role { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    private User() { }
}