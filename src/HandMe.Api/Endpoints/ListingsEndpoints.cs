using HandMe.Infrastructure.Persistence;
using HandMe.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace HandMe.Api.Endpoints;

public static class ListingsEndpoints
{
    public static IEndpointRouteBuilder MapListingsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/listings")
            .WithTags("Listings");

        group.MapGet("/", async (HandMeDbContext db, CancellationToken cancellationToken) =>
        {
            var listings = await db.Listings
                .AsNoTracking()
                .Where(l => l.Status != ListingStatus.Removed)
                .OrderByDescending(l => l.CreatedAtUtc)
                .Select(l => ToResponse(l))
                .ToListAsync(cancellationToken);

            return Results.Ok(listings);
        });

        group.MapGet("/{id:guid}", async (Guid id, HandMeDbContext db, CancellationToken cancellationToken) =>
        {
            var listing = await db.Listings
                .AsNoTracking()
                .FirstOrDefaultAsync(l => l.Id == id && l.Status != ListingStatus.Removed, cancellationToken);

            return listing is null
                ? Results.NotFound()
                : Results.Ok(ToResponse(listing));
        });

        group.MapPost("/", async (
            CreateListingRequest request,
            HandMeDbContext db,
            CancellationToken cancellationToken) =>
        {
            Listing listing;
            try
            {
                listing = Listing.Create(
                    request.Title,
                    request.Description,
                    request.Price,
                    request.Currency,
                    DateTimeOffset.UtcNow);
            }
            catch (ArgumentException ex)
            {
                return Results.Problem(
                    title: "Invalid listing data",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest);
            }

            db.Listings.Add(listing);
            await db.SaveChangesAsync(cancellationToken);

            return Results.Created($"/api/listings/{listing.Id}", ToResponse(listing));
        });

        group.MapPut("/{id:guid}", async (
            Guid id,
            UpdateListingRequest request,
            HandMeDbContext db,
            CancellationToken cancellationToken) =>
        {
            var listing = await db.Listings
                .FirstOrDefaultAsync(l => l.Id == id && l.Status != ListingStatus.Removed, cancellationToken);

            if (listing is null)
            {
                return Results.NotFound();
            }

            try
            {
                listing.Update(
                    request.Title,
                    request.Description,
                    request.Price,
                    request.Currency,
                    DateTimeOffset.UtcNow);
            }
            catch (ArgumentException ex)
            {
                return Results.Problem(
                    title: "Invalid listing data",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Problem(
                    title: "Listing cannot be updated",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status409Conflict);
            }

            try
            {
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Results.Problem(
                    title: "Concurrency conflict",
                    detail: "This listing was modified by another request. Reload and try again.",
                    statusCode: StatusCodes.Status409Conflict);
            }

            return Results.Ok(ToResponse(listing));
        });

        group.MapDelete("/{id:guid}", async (
            Guid id,
            HandMeDbContext db,
            CancellationToken cancellationToken) =>
        {
            var listing = await db.Listings
                .FirstOrDefaultAsync(l => l.Id == id && l.Status != ListingStatus.Removed, cancellationToken);

            if (listing is null)
            {
                return Results.NotFound();
            }

            try
            {
                listing.MarkRemoved(DateTimeOffset.UtcNow);
                await db.SaveChangesAsync(cancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                return Results.Problem(
                    title: "Listing cannot be removed",
                    detail: ex.Message,
                    statusCode: StatusCodes.Status409Conflict);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Results.Problem(
                    title: "Concurrency conflict",
                    detail: "This listing was modified by another request. Reload and try again.",
                    statusCode: StatusCodes.Status409Conflict);
            }

            return Results.NoContent();
        });

        return app;
    }

    private static ListingResponse ToResponse(Listing listing) => new(
        listing.Id,
        listing.Title,
        listing.Description,
        listing.Price,
        listing.Currency,
        listing.Status.ToString(),
        listing.CreatedAtUtc,
        listing.UpdatedAtUtc);
}

public sealed record CreateListingRequest(
    string Title,
    string Description,
    decimal Price,
    string Currency = "EUR");

public sealed record UpdateListingRequest(
    string Title,
    string Description,
    decimal Price,
    string Currency = "EUR");

public sealed record ListingResponse(
    Guid Id,
    string Title,
    string Description,
    decimal Price,
    string Currency,
    string Status,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);
