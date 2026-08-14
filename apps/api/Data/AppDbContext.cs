using LumoPhotos.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LumoPhotos.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<CustomerProfile> CustomerProfiles => Set<CustomerProfile>();
    public DbSet<PhotographerProfile> PhotographerProfiles => Set<PhotographerProfile>();
    public DbSet<PhotographerApplication> PhotographerApplications => Set<PhotographerApplication>();
    public DbSet<PortfolioItem> PortfolioItems => Set<PortfolioItem>();
    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<PackageExtra> PackageExtras => Set<PackageExtra>();
    public DbSet<AvailabilityRule> AvailabilityRules => Set<AvailabilityRule>();
    public DbSet<AvailabilityBlock> AvailabilityBlocks => Set<AvailabilityBlock>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingExtra> BookingExtras => Set<BookingExtra>();
    public DbSet<BookingStatusChange> BookingStatusChanges => Set<BookingStatusChange>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Refund> Refunds => Set<Refund>();
    public DbSet<Payout> Payouts => Set<Payout>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ContentPage> ContentPages => Set<ContentPage>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();
    public DbSet<PlatformSetting> PlatformSettings => Set<PlatformSetting>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<PhotographerProfile>().HasIndex(x => x.Slug).IsUnique();
        builder.Entity<ServiceCategory>().HasIndex(x => x.Slug).IsUnique();
        builder.Entity<PlatformSetting>().HasIndex(x => x.Key).IsUnique();
        builder.Entity<Booking>().HasIndex(x => x.Reference).IsUnique();
        builder.Entity<Favorite>().HasIndex(x => new { x.CustomerUserId, x.PhotographerProfileId }).IsUnique();
        builder.Entity<PhotographerProfile>().Property(x => x.Rating).HasPrecision(2, 1);
        builder.Entity<Booking>().Property(x => x.Status).HasConversion<string>();
        builder.Entity<Booking>().Property(x => x.PaymentStatus).HasConversion<string>();
        builder.Entity<Payment>().Property(x => x.Status).HasConversion<string>();
        builder.Entity<BookingStatusChange>().Property(x => x.Status).HasConversion<string>();
        builder.Entity<Package>().HasOne(x => x.ServiceCategory).WithMany().OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Booking>().HasOne(x => x.Package).WithMany().OnDelete(DeleteBehavior.Restrict);
        builder.Entity<Booking>().HasOne(x => x.PhotographerProfile).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}

