using HandMe.Infrastructure.Persistence.Entities;

namespace HandMe.Tests;

public sealed class ListingTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 27, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_ValidInput_NormalizesFieldsAndSetsActiveStatus()
    {
        var listing = Listing.Create(
            "  Vintage Jacket  ",
            "  Barely worn denim jacket  ",
            24.996m,
            " eur ",
            Now);

        Assert.NotEqual(Guid.Empty, listing.Id);
        Assert.Equal("Vintage Jacket", listing.Title);
        Assert.Equal("Barely worn denim jacket", listing.Description);
        Assert.Equal(25.00m, listing.Price);
        Assert.Equal("EUR", listing.Currency);
        Assert.Equal(ListingStatus.Active, listing.Status);
        Assert.Equal(Now, listing.CreatedAtUtc);
        Assert.Equal(Now, listing.UpdatedAtUtc);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10.50)]
    public void Create_NonPositivePrice_ThrowsArgumentOutOfRangeException(decimal price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            Listing.Create("Coat", "Warm wool coat", price, "EUR", Now));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankTitle_ThrowsArgumentException(string title)
    {
        Assert.Throws<ArgumentException>(() =>
            Listing.Create(title, "Description", 10m, "EUR", Now));
    }

    [Theory]
    [InlineData("")]
    [InlineData("EU")]
    [InlineData("EURO")]
    [InlineData("E1R")]
    public void Create_InvalidCurrency_ThrowsArgumentException(string currency)
    {
        Assert.Throws<ArgumentException>(() =>
            Listing.Create("Coat", "Warm wool coat", 10m, currency, Now));
    }

    [Fact]
    public void Update_ActiveListing_UpdatesFieldsAndTimestamp()
    {
        var listing = Listing.Create("Old Title", "Old desc", 10m, "EUR", Now);
        var later = Now.AddMinutes(30);

        listing.Update("New Title", "New desc", 15.50m, "usd", later);

        Assert.Equal("New Title", listing.Title);
        Assert.Equal("New desc", listing.Description);
        Assert.Equal(15.50m, listing.Price);
        Assert.Equal("USD", listing.Currency);
        Assert.Equal(Now, listing.CreatedAtUtc);
        Assert.Equal(later, listing.UpdatedAtUtc);
    }

    [Fact]
    public void MarkRemoved_ActiveListing_TransitionsToRemoved()
    {
        var listing = Listing.Create("Coat", "Warm wool coat", 30m, "EUR", Now);
        var later = Now.AddHours(1);

        listing.MarkRemoved(later);

        Assert.Equal(ListingStatus.Removed, listing.Status);
        Assert.Equal(later, listing.UpdatedAtUtc);
    }

    [Fact]
    public void Update_RemovedListing_ThrowsInvalidOperationException()
    {
        var listing = Listing.Create("Coat", "Warm wool coat", 30m, "EUR", Now);
        listing.MarkRemoved(Now.AddMinutes(5));

        Assert.Throws<InvalidOperationException>(() =>
            listing.Update("New Title", "New desc", 20m, "EUR", Now.AddMinutes(10)));
    }
}
