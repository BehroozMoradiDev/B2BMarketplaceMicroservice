namespace Catalog.Domain.ValueObjects;

public sealed record Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency is required.");

        if (currency.Trim().Length != 3)
            throw new ArgumentException("Currency must be exactly 3 characters.");

        Amount = amount;
        Currency = currency.Trim().ToUpperInvariant();
    }
}