using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using LumoPhotos.Api.Data;
using LumoPhotos.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LumoPhotos.Api.Controllers;

[ApiController]
[Route("api/bookings")]
public sealed class BookingsController(BookingService bookingService, AppDbContext db) : ControllerBase
{
    [HttpPost("quote")]
    public async Task<IActionResult> Quote(QuoteRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await bookingService.QuoteAsync(request.PackageId, request.DistanceKm, request.ExtraIds ?? [], cancellationToken)); }
        catch (Exception exception) when (exception is InvalidOperationException or KeyNotFoundException) { return BadRequest(new ProblemDetails { Title = exception.Message }); }
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var booking = await bookingService.CreateAsync(userId, new CreateBookingCommand(request.PackageId, request.StartUtc, request.Location, request.DistanceKm, request.ExtraIds ?? [], request.PaymentCardNumber), cancellationToken);
            return Ok(new { booking.Id, booking.Reference, booking.Status, booking.TotalCents, booking.DepositCents, booking.BalanceCents });
        }
        catch (Exception exception) when (exception is InvalidOperationException or KeyNotFoundException) { return BadRequest(new ProblemDetails { Title = exception.Message }); }
    }

    [Authorize]
    [HttpGet("mine")]
    public async Task<IActionResult> Mine(CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(await db.Bookings.AsNoTracking().Where(x => x.CustomerUserId == userId).OrderByDescending(x => x.StartUtc).Select(x => new
        {
            x.Id, x.Reference, x.EventType, x.Location, x.StartUtc, x.Status, x.PaymentStatus,
            x.TotalCents, x.DepositCents, x.BalanceCents, Photographer = x.PhotographerProfile.DisplayName,
            Package = x.Package.Name
        }).ToListAsync(cancellationToken));
    }
}

public sealed record QuoteRequest(Guid PackageId, int DistanceKm, IReadOnlyCollection<Guid>? ExtraIds);
public sealed record CreateBookingRequest(Guid PackageId, DateTimeOffset StartUtc, [Required, StringLength(150)] string Location, int DistanceKm, IReadOnlyCollection<Guid>? ExtraIds, [Required] string PaymentCardNumber);

