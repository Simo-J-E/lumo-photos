using Microsoft.AspNetCore.Identity;

namespace LumoPhotos.Api.Models;

public sealed class AppUser : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = "";
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public enum BookingStatus { Draft, AwaitingPayment, Confirmed, Completed, Cancelled, Refunded }
public enum PaymentStatus { Pending, Paid, Failed, Refunded }

public sealed class CustomerProfile
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = null!;
    public string Phone { get; set; } = "";
}

public sealed class PhotographerProfile
{
    public Guid Id { get; set; }
    public Guid? UserId { get; set; }
    public AppUser? User { get; set; }
    public string Slug { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string LegalBusinessName { get; set; } = "";
    public string BusinessId { get; set; } = "";
    public string City { get; set; } = "";
    public int ServiceRadiusKm { get; set; }
    public string Languages { get; set; } = "Finnish, English";
    public string Biography { get; set; } = "";
    public string Specialties { get; set; } = "";
    public string Style { get; set; } = "";
    public int YearsExperience { get; set; }
    public bool IsVerified { get; set; }
    public bool IsApproved { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
    public string PortraitUrl { get; set; } = "";
    public string ResponseTime { get; set; } = "Usually replies within 4 hours";
    public string CancellationTerms { get; set; } = "Free cancellation within 48 hours of booking. The deposit is non-refundable after that.";
    public ICollection<PortfolioItem> Portfolio { get; set; } = [];
    public ICollection<Package> Packages { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}

public sealed class PhotographerApplication
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Status { get; set; } = "Pending";
    public string SubmissionJson { get; set; } = "{}";
    public DateTimeOffset SubmittedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class PortfolioItem
{
    public Guid Id { get; set; }
    public Guid PhotographerProfileId { get; set; }
    public PhotographerProfile PhotographerProfile { get; set; } = null!;
    public string ImageUrl { get; set; } = "";
    public string AltText { get; set; } = "";
    public int SortOrder { get; set; }
}

public sealed class ServiceCategory
{
    public Guid Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int StartingPriceCents { get; set; }
    public string TypicalDelivery { get; set; } = "Within four weeks";
}

public sealed class Package
{
    public Guid Id { get; set; }
    public Guid PhotographerProfileId { get; set; }
    public PhotographerProfile PhotographerProfile { get; set; } = null!;
    public Guid ServiceCategoryId { get; set; }
    public ServiceCategory ServiceCategory { get; set; } = null!;
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int PriceCents { get; set; }
    public int DurationMinutes { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class PackageExtra
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public int PriceCents { get; set; }
}

public sealed class AvailabilityRule { public Guid Id { get; set; } public Guid PhotographerProfileId { get; set; } public DayOfWeek Day { get; set; } public TimeOnly Start { get; set; } public TimeOnly End { get; set; } }
public sealed class AvailabilityBlock { public Guid Id { get; set; } public Guid PhotographerProfileId { get; set; } public DateTimeOffset StartUtc { get; set; } public DateTimeOffset EndUtc { get; set; } public string Reason { get; set; } = "Blocked"; }

public sealed class Booking
{
    public Guid Id { get; set; }
    public string Reference { get; set; } = "";
    public Guid CustomerUserId { get; set; }
    public Guid PhotographerProfileId { get; set; }
    public PhotographerProfile PhotographerProfile { get; set; } = null!;
    public Guid PackageId { get; set; }
    public Package Package { get; set; } = null!;
    public string EventType { get; set; } = "";
    public string Location { get; set; } = "";
    public DateTimeOffset StartUtc { get; set; }
    public DateTimeOffset EndUtc { get; set; }
    public BookingStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public int PackagePriceCents { get; set; }
    public int ExtrasCents { get; set; }
    public int TravelCents { get; set; }
    public int TotalCents { get; set; }
    public int DepositCents { get; set; }
    public int BalanceCents { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<BookingExtra> Extras { get; set; } = [];
    public ICollection<BookingStatusChange> StatusHistory { get; set; } = [];
}

public sealed class BookingExtra { public Guid Id { get; set; } public Guid BookingId { get; set; } public Guid PackageExtraId { get; set; } public string Name { get; set; } = ""; public int PriceCents { get; set; } }
public sealed class BookingStatusChange { public Guid Id { get; set; } public Guid BookingId { get; set; } public BookingStatus Status { get; set; } public Guid ActorUserId { get; set; } public DateTimeOffset ChangedAtUtc { get; set; } = DateTimeOffset.UtcNow; }
public sealed class Payment { public Guid Id { get; set; } public Guid BookingId { get; set; } public string ProviderReference { get; set; } = ""; public int AmountCents { get; set; } public PaymentStatus Status { get; set; } public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow; }
public sealed class Refund { public Guid Id { get; set; } public Guid PaymentId { get; set; } public int AmountCents { get; set; } public string Reason { get; set; } = ""; public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow; }
public sealed class Payout { public Guid Id { get; set; } public Guid PhotographerProfileId { get; set; } public int AmountCents { get; set; } public string Status { get; set; } = "Pending"; }
public sealed class Conversation { public Guid Id { get; set; } public Guid CustomerUserId { get; set; } public Guid PhotographerProfileId { get; set; } public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow; }
public sealed class Message { public Guid Id { get; set; } public Guid ConversationId { get; set; } public Guid SenderUserId { get; set; } public string Body { get; set; } = ""; public DateTimeOffset SentAtUtc { get; set; } = DateTimeOffset.UtcNow; }
public sealed class Favorite { public Guid Id { get; set; } public Guid CustomerUserId { get; set; } public Guid PhotographerProfileId { get; set; } }
public sealed class Review { public Guid Id { get; set; } public Guid PhotographerProfileId { get; set; } public PhotographerProfile PhotographerProfile { get; set; } = null!; public string CustomerName { get; set; } = ""; public int Rating { get; set; } public string Body { get; set; } = ""; public bool IsVerified { get; set; } = true; public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow; }
public sealed class Report { public Guid Id { get; set; } public Guid ReporterUserId { get; set; } public string TargetType { get; set; } = "Message"; public Guid TargetId { get; set; } public string Reason { get; set; } = ""; public string Status { get; set; } = "Open"; }
public sealed class Notification { public Guid Id { get; set; } public Guid UserId { get; set; } public string Title { get; set; } = ""; public bool IsRead { get; set; } }
public sealed class ContentPage { public Guid Id { get; set; } public string Slug { get; set; } = ""; public string Title { get; set; } = ""; public string Body { get; set; } = ""; }
public sealed class AuditEvent { public Guid Id { get; set; } public Guid? ActorUserId { get; set; } public string Action { get; set; } = ""; public string Target { get; set; } = ""; public string Reason { get; set; } = ""; public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow; }
public sealed class PlatformSetting { public Guid Id { get; set; } public string Key { get; set; } = ""; public string Value { get; set; } = ""; }
