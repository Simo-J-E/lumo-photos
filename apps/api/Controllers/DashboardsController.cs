using LumoPhotos.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LumoPhotos.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
public sealed class DashboardsController(AppDbContext db) : ControllerBase
{
    [Authorize(Roles = "Photographer")]
    [HttpGet("photographer")]
    public async Task<IActionResult> Photographer(CancellationToken cancellationToken)
    {
        var profile = await db.PhotographerProfiles.AsNoTracking().Where(x => x.UserId != null).Select(x => new { x.Id, x.DisplayName, x.IsApproved, x.Rating, PortfolioCount = x.Portfolio.Count, PackageCount = x.Packages.Count }).FirstAsync(cancellationToken);
        var bookings = await db.Bookings.AsNoTracking().Where(x => x.PhotographerProfileId == profile.Id).OrderBy(x => x.StartUtc).Select(x => new { x.Reference, x.EventType, x.StartUtc, x.Status, x.TotalCents }).ToListAsync(cancellationToken);
        return Ok(new { profile.DisplayName, profile.IsApproved, profile.Rating, profile.PortfolioCount, profile.PackageCount, bookings, EarningsCents = bookings.Where(x => x.Status.ToString() == "Completed").Sum(x => x.TotalCents * 88 / 100) });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public async Task<IActionResult> Admin(CancellationToken cancellationToken) => Ok(new
    {
        Customers = await db.CustomerProfiles.CountAsync(cancellationToken),
        Photographers = await db.PhotographerProfiles.CountAsync(cancellationToken),
        PendingApprovals = await db.PhotographerApplications.CountAsync(x => x.Status == "Pending", cancellationToken),
        Bookings = await db.Bookings.CountAsync(cancellationToken),
        GrossBookingCents = await db.Bookings.SumAsync(x => x.TotalCents, cancellationToken),
        Settings = await db.PlatformSettings.AsNoTracking().OrderBy(x => x.Key).ToListAsync(cancellationToken),
        RecentAudit = await db.AuditEvents.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).Take(10).ToListAsync(cancellationToken)
    });
}
