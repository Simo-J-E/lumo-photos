using LumoPhotos.Api.Data;
using LumoPhotos.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LumoPhotos.Api.Controllers;

[ApiController]
[Route("api/public")]
public sealed class PublicController(AppDbContext db) : ControllerBase
{
    [HttpGet("home")]
    public async Task<IActionResult> Home(CancellationToken cancellationToken)
    {
        var featuredQuery = BasePhotographers().OrderByDescending(x => x.Rating).Take(4);
        var featured = await ToCardsAsync(featuredQuery, cancellationToken);
        var categories = await db.ServiceCategories.AsNoTracking().OrderBy(x => x.StartingPriceCents).Select(x => new
        {
            x.Slug, x.Name, x.Description, x.StartingPriceCents, x.TypicalDelivery
        }).ToListAsync(cancellationToken);
        var reviews = await db.Reviews.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).Take(3).Select(x => new
        {
            x.CustomerName, x.Rating, x.Body, x.IsVerified, x.CreatedAtUtc,
            PhotographerName = x.PhotographerProfile.DisplayName
        }).ToListAsync(cancellationToken);
        return Ok(new { featured, categories, reviews });
    }

    [HttpGet("photographers")]
    public async Task<IActionResult> Search(
        [FromQuery] string? city, [FromQuery] string? eventType, [FromQuery] int? budget,
        [FromQuery] double? rating, [FromQuery] bool? verified, [FromQuery] string? sort,
        CancellationToken cancellationToken)
    {
        var query = BasePhotographers();
        if (!string.IsNullOrWhiteSpace(city))
        {
            var cityPattern = $"%{city.Trim()}%";
            query = query.Where(x => EF.Functions.ILike(x.City, cityPattern));
        }
        if (!string.IsNullOrWhiteSpace(eventType))
        {
            var eventPattern = $"%{eventType.Trim()}%";
            query = query.Where(x => EF.Functions.ILike(x.Specialties, eventPattern) ||
                x.Packages.Any(p => p.IsActive && (EF.Functions.ILike(p.Name, eventPattern) || EF.Functions.ILike(p.ServiceCategory.Name, eventPattern))));
        }
        if (budget.HasValue) query = query.Where(x => x.Packages.Any(p => p.IsActive && p.PriceCents <= budget.Value * 100));
        if (rating.HasValue) query = query.Where(x => x.Rating >= rating.Value);
        if (verified == true) query = query.Where(x => x.IsVerified);
        query = sort switch
        {
            "price" => query.OrderBy(x => x.Packages.Where(p => p.IsActive).Min(p => (int?)p.PriceCents) ?? int.MaxValue),
            "rating" => query.OrderByDescending(x => x.Rating),
            "reviews" => query.OrderByDescending(x => x.ReviewCount),
            _ => query.OrderByDescending(x => x.IsVerified).ThenByDescending(x => x.Rating)
        };
        return Ok(await ToCardsAsync(query, cancellationToken));
    }

    [HttpGet("photographers/{slug}")]
    public async Task<IActionResult> Profile(string slug, CancellationToken cancellationToken)
    {
        var profile = await db.PhotographerProfiles.AsNoTracking().Where(x => x.Slug == slug && x.IsApproved).Select(x => new
        {
            x.Id, x.Slug, x.DisplayName, x.City, x.Languages, x.IsVerified, x.Rating, x.ReviewCount,
            x.Biography, x.Specialties, x.Style, x.YearsExperience, x.PortraitUrl, x.ResponseTime,
            x.CancellationTerms, x.ServiceRadiusKm,
            Portfolio = x.Portfolio.OrderBy(p => p.SortOrder).Select(p => new { p.Id, p.ImageUrl, p.AltText }),
            Packages = x.Packages.Where(p => p.IsActive).OrderBy(p => p.PriceCents).Select(p => new { p.Id, p.Name, p.Description, p.PriceCents, p.DurationMinutes, Category = p.ServiceCategory.Name }),
            Reviews = x.Reviews.OrderByDescending(r => r.CreatedAtUtc).Select(r => new { r.Id, r.CustomerName, r.Rating, r.Body, r.IsVerified, r.CreatedAtUtc })
        }).SingleOrDefaultAsync(cancellationToken);
        return profile is null ? NotFound(new ProblemDetails { Title = "Photographer not found" }) : Ok(profile);
    }

    [HttpGet("extras")]
    public async Task<IActionResult> Extras(CancellationToken cancellationToken) => Ok(await db.PackageExtras.AsNoTracking().OrderBy(x => x.PriceCents).ToListAsync(cancellationToken));

    private IQueryable<PhotographerProfile> BasePhotographers() => db.PhotographerProfiles.AsNoTracking().Where(x => x.IsApproved);

    private static async Task<List<PhotographerCard>> ToCardsAsync(IQueryable<PhotographerProfile> query, CancellationToken cancellationToken)
    {
        var rows = await query.Select(x => new PhotographerCardRow(
            x.Id, x.Slug, x.DisplayName, x.City, x.IsVerified, x.Rating, x.ReviewCount,
            x.Specialties, x.Style, x.PortraitUrl,
            x.Packages.Where(p => p.IsActive).Min(p => (int?)p.PriceCents) ?? 0,
            x.Packages.Where(p => p.IsActive).OrderBy(p => p.PriceCents).Select(p => p.Name).FirstOrDefault() ?? "Photography session"
        )).ToListAsync(cancellationToken);

        var today = DateTime.UtcNow;
        return rows.Select(x => new PhotographerCard(
            x.Id, x.Slug, x.DisplayName, x.City, x.IsVerified, x.Rating, x.ReviewCount,
            x.Specialties, x.Style, x.PortraitUrl, x.StartingPriceCents, x.StartingPackage,
            DateOnly.FromDateTime(today.AddDays(3 + x.ReviewCount % 9))
        )).ToList();
    }
}

public sealed record PhotographerCard(Guid Id, string Slug, string DisplayName, string City, bool IsVerified,
    double Rating, int ReviewCount, string Specialties, string Style, string PortraitUrl,
    int StartingPriceCents, string StartingPackage, DateOnly NextAvailableDate);

internal sealed record PhotographerCardRow(Guid Id, string Slug, string DisplayName, string City, bool IsVerified,
    double Rating, int ReviewCount, string Specialties, string Style, string PortraitUrl,
    int StartingPriceCents, string StartingPackage);
