namespace HandMe.Infrastructure.Persistence.Entities;

public sealed class Listing
{
    public const int TitleMaxLength = 120;
    public const int DescriptionMaxLength = 2000;
    public const int CurrencyLength = 3;

    // Required by EF Core for materialization.
    private Listing()
    {
    }

    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public string Currency { get; private set; } = "EUR";
    public ListingStatus Status { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public static Listing Create(
        string title,
        string description,
        decimal price,
        string currency,
        DateTimeOffset nowUtc)
    {
        var normalizedTitle = NormalizeRequired(title, nameof(title), TitleMaxLength);
        var normalizedDescription = NormalizeRequired(description, nameof(description), DescriptionMaxLength);
        var normalizedPrice = ValidatePrice(price);
        var normalizedCurrency = NormalizeCurrency(currency);

        return new Listing
        {
            Id = Guid.NewGuid(),
            Title = normalizedTitle,
            Description = normalizedDescription,
            Price = normalizedPrice,
            Currency = normalizedCurrency,
            Status = ListingStatus.Active,
            CreatedAtUtc = nowUtc,
            UpdatedAtUtc = nowUtc
        };
    }

    public void Update(
        string title,
        string description,
        decimal price,
        string currency,
        DateTimeOffset nowUtc)
    {
        if (Status != ListingStatus.Active)
        {
            throw new InvalidOperationException($"Cannot edit a listing while its status is '{Status}'.");
        }

        Title = NormalizeRequired(title, nameof(title), TitleMaxLength);
        Description = NormalizeRequired(description, nameof(description), DescriptionMaxLength);
        Price = ValidatePrice(price);
        Currency = NormalizeCurrency(currency);
        UpdatedAtUtc = nowUtc;
    }

    public void MarkRemoved(DateTimeOffset nowUtc)
    {
        if (Status == ListingStatus.Removed)
        {
            return;
        }

        if (Status is ListingStatus.Reserved or ListingStatus.Sold)
        {
            throw new InvalidOperationException($"Cannot remove a listing while its status is '{Status}'.");
        }

        Status = ListingStatus.Removed;
        UpdatedAtUtc = nowUtc;
    }

    private static string NormalizeRequired(string value, string paramName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{paramName} is required.", paramName);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new ArgumentException($"{paramName} must be {maxLength} characters or fewer.", paramName);
        }

        return trimmed;
    }

    private static decimal ValidatePrice(decimal price)
    {
        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be greater than zero.");
        }

        return decimal.Round(price, 2, MidpointRounding.ToEven);
    }

    private static string NormalizeCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency is required.", nameof(currency));
        }

        var normalized = currency.Trim().ToUpperInvariant();
        if (normalized.Length != CurrencyLength || !normalized.All(char.IsAsciiLetter))
        {
            throw new ArgumentException("Currency must be a 3-letter ISO code (e.g. EUR, USD, GBP).", nameof(currency));
        }

        return normalized;
    }
}
