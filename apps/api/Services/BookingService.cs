using System.Data;
using LumoPhotos.Api.Data;
using LumoPhotos.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LumoPhotos.Api.Services;

public sealed record BookingQuote(
    int PackagePriceCents, int ExtrasCents, int TravelCents, int TaxCents,
    int TotalCents, int DepositCents, int BalanceCents);

public sealed record CreateBookingCommand(
    Guid PackageId, DateTimeOffset StartUtc, string Location, int DistanceKm,
    IReadOnlyCollection<Guid> ExtraIds, string PaymentCardNumber);

public sealed class BookingService(AppDbContext db, IEmailService email)
{
    public async Task<BookingQuote> QuoteAsync(Guid packageId, int distanceKm, IReadOnlyCollection<Guid> extraIds, CancellationToken cancellationToken)
    {
        var package = await db.Packages.AsNoTracking().SingleOrDefaultAsync(x => x.Id == packageId && x.IsActive, cancellationToken)
            ?? throw new KeyNotFoundException("The selected package was not found.");
        var extras = await db.PackageExtras.AsNoTracking().Where(x => extraIds.Contains(x.Id)).ToListAsync(cancellationToken);
        if (extras.Count != extraIds.Distinct().Count()) throw new InvalidOperationException("One or more extras are invalid.");

        var settings = await db.PlatformSettings.AsNoTracking().ToDictionaryAsync(x => x.Key, x => x.Value, cancellationToken);
        var includedKm = int.Parse(settings.GetValueOrDefault("TravelIncludedKm", "30"));
        var travelRate = int.Parse(settings.GetValueOrDefault("TravelPriceCentsPerKm", "65"));
        var depositPercent = int.Parse(settings.GetValueOrDefault("DepositPercent", "30"));
        var extrasCents = extras.Sum(x => x.PriceCents);
        var travelCents = Math.Max(0, distanceKm - includedKm) * travelRate;
        var total = package.PriceCents + extrasCents + travelCents;
        var deposit = (int)Math.Round(total * (depositPercent / 100m), MidpointRounding.AwayFromZero);
        return new BookingQuote(package.PriceCents, extrasCents, travelCents, 0, total, deposit, total - deposit);
    }

    public async Task<Booking> CreateAsync(Guid customerId, CreateBookingCommand command, CancellationToken cancellationToken)
    {
        if (command.StartUtc <= DateTimeOffset.UtcNow) throw new InvalidOperationException("Choose a future date and time.");
        if (command.PaymentCardNumber.Replace(" ", "") != "4242424242424242")
            throw new InvalidOperationException("Use the test card 4242 4242 4242 4242.");

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var package = await db.Packages.Include(x => x.PhotographerProfile).SingleOrDefaultAsync(x => x.Id == command.PackageId && x.IsActive, cancellationToken)
            ?? throw new KeyNotFoundException("The selected package was not found.");
        var end = command.StartUtc.AddMinutes(package.DurationMinutes);
        var overlaps = await db.Bookings.AnyAsync(x =>
            x.PhotographerProfileId == package.PhotographerProfileId &&
            x.Status == BookingStatus.Confirmed &&
            command.StartUtc < x.EndUtc && end > x.StartUtc, cancellationToken);
        if (overlaps) throw new InvalidOperationException("This photographer is no longer available at the selected time.");

        var quote = await QuoteAsync(command.PackageId, command.DistanceKm, command.ExtraIds, cancellationToken);
        var extras = await db.PackageExtras.Where(x => command.ExtraIds.Contains(x.Id)).ToListAsync(cancellationToken);
        var booking = new Booking
        {
            Id = Guid.NewGuid(), Reference = $"LUMO-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}",
            CustomerUserId = customerId, PhotographerProfileId = package.PhotographerProfileId,
            PackageId = package.Id, EventType = package.ServiceCategory?.Name ?? package.Name,
            Location = command.Location.Trim(), StartUtc = command.StartUtc, EndUtc = end,
            Status = BookingStatus.Confirmed, PaymentStatus = PaymentStatus.Paid,
            PackagePriceCents = quote.PackagePriceCents, ExtrasCents = quote.ExtrasCents,
            TravelCents = quote.TravelCents, TotalCents = quote.TotalCents,
            DepositCents = quote.DepositCents, BalanceCents = quote.BalanceCents
        };
        booking.Extras = extras.Select(x => new BookingExtra { Id = Guid.NewGuid(), PackageExtraId = x.Id, Name = x.Name, PriceCents = x.PriceCents }).ToList();
        booking.StatusHistory.Add(new BookingStatusChange { Id = Guid.NewGuid(), Status = BookingStatus.Confirmed, ActorUserId = customerId });
        db.Bookings.Add(booking);
        db.Payments.Add(new Payment { Id = Guid.NewGuid(), BookingId = booking.Id, ProviderReference = $"test_{Guid.NewGuid():N}", AmountCents = quote.DepositCents, Status = PaymentStatus.Paid });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        var customerEmail = await db.Users.AsNoTracking().Where(x => x.Id == customerId).Select(x => x.Email).SingleOrDefaultAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(customerEmail))
            await email.SendAsync(customerEmail, $"Booking {booking.Reference} confirmed", $"Your booking with {package.PhotographerProfile.DisplayName} is confirmed. Deposit paid: EUR {quote.DepositCents / 100m:0.00}. Remaining balance: EUR {quote.BalanceCents / 100m:0.00}.", cancellationToken);
        return booking;
    }
}
