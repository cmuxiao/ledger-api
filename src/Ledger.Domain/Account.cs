namespace Ledger.Domain;

public enum AccountType { Asset, Liability, Equity, Revenue, Expense }
public enum AccountStatus { Active, Frozen, Closed }

public sealed class Account
{
    public Guid Id { get; private set; }
    public Guid OwnerId { get; private set; }
    public string Currency { get; private set; } = default!;
    public AccountType Type { get; private set; }
    public AccountStatus Status { get; private set; }
    public bool AllowNegative { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Account() { } // for EF

    public static Account Open(Guid ownerId, string currency, AccountType type, DateTimeOffset now)
    {
        if (currency is not { Length: 3 } || !currency.All(char.IsAsciiLetterUpper))
            throw new ArgumentException("Currency must be a 3-letter ISO code.", nameof(currency));

        return new Account
        {
            Id = Guid.CreateVersion7(),
            OwnerId = ownerId,
            Currency = currency,
            Type = type,
            Status = AccountStatus.Active,
            CreatedAt = now
        };
    }
}