using LumoPhotos.Api.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LumoPhotos.Api.Data;

public static class SeedData
{
    public static async Task InitialiseAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var users = services.GetRequiredService<UserManager<AppUser>>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        foreach (var role in new[] { "Customer", "Photographer", "Admin" })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole<Guid>(role));

        var customer = await EnsureUser(users, "customer@lumo.local", "Demo Customer", "Customer123!", "Customer");
        var photographerUser = await EnsureUser(users, "aino@lumo.local", "Aino Lehto", "Photographer123!", "Photographer");
        await EnsureUser(users, "admin@lumo.local", "Lumo Admin", "Admin12345!", "Admin");

        if (await db.PhotographerProfiles.AnyAsync()) return;

        db.CustomerProfiles.Add(new CustomerProfile { Id = Guid.NewGuid(), UserId = customer.Id, Phone = "+358 40 123 4567" });

        var categoryRows = new[]
        {
            ("weddings", "Weddings", "Coverage from preparations to the evening reception.", 79000, "Within four weeks"),
            ("proposals", "Proposals", "Discreet planning and photography of the proposal.", 39000, "Within two weeks"),
            ("engagements", "Engagements", "A relaxed portrait session at a chosen location.", 32000, "Within two weeks"),
            ("graduations", "Graduations", "Portraits at the school, studio, or outdoors.", 22000, "Within two weeks"),
            ("families", "Family photos", "A guided family session at home or outdoors.", 24000, "Within two weeks"),
            ("private-events", "Private events", "Natural event coverage for birthdays and celebrations.", 59000, "Within three weeks"),
            ("company-events", "Company events", "Event and team photographs with commercial web rights.", 75000, "Within three weeks")
        };
        var categories = categoryRows.Select(x => new ServiceCategory
        {
            Id = Guid.NewGuid(), Slug = x.Item1, Name = x.Item2, Description = x.Item3,
            StartingPriceCents = x.Item4, TypicalDelivery = x.Item5
        }).ToList();
        db.ServiceCategories.AddRange(categories);

        var people = new[]
        {
            ("aino-lehto", "Aino Lehto", "Turku", "Documentary", 4.9, 38, "I photograph weddings and families with calm direction and natural colour.", "Weddings, families", photographerUser.Id),
            ("oskari-niemi", "Oskari Niemi", "Helsinki", "Editorial", 4.7, 29, "Clean compositions, direct flash, and careful coverage for modern city weddings.", "Weddings, company events", (Guid?)null),
            ("ella-ranta", "Ella Ranta", "Tampere", "Warm and candid", 4.8, 42, "Relaxed sessions for couples and families, with help when you need direction.", "Engagements, families", (Guid?)null),
            ("malik-hassan", "Malik Hassan", "Espoo", "Cinematic", 4.6, 24, "I plan light and locations closely for proposals, portraits, and private events.", "Proposals, private events", (Guid?)null),
            ("saara-koskinen", "Saara Koskinen", "Vantaa", "Natural light", 4.5, 18, "Simple, honest photographs with soft colour and an easy pace.", "Families, graduations", (Guid?)null),
            ("leo-virtanen", "Leo Virtanen", "Helsinki", "Photojournalistic", 4.8, 51, "Fast and unobtrusive event coverage with consistent delivery.", "Company events, weddings", (Guid?)null),
            ("mira-salmi", "Mira Salmi", "Turku", "Fine art", 5.0, 16, "Considered portraits and small weddings with detailed preparation.", "Engagements, weddings", (Guid?)null),
            ("joonas-laine", "Joonas Laine", "Tampere", "Bold colour", 4.4, 21, "Confident colour, clear direction, and quick delivery for celebrations.", "Graduations, private events", (Guid?)null)
        };

        var imageIds = new[] { "1523438885200-e635ba2c371e", "1511285560929-80b456fea0bc", "1522673607200-164d1b6ce486", "1519741497674-611481863552", "1494790108377-be9c29b29330", "1507504031003-b417219a0fde", "1519225421980-715cb0215aed", "1500530855697-b586d89ba3ee", "1507504031003-b417219a0fde", "1488426862026-3ee34a7d66df" };
        var profiles = new List<PhotographerProfile>();
        for (var i = 0; i < people.Length; i++)
        {
            var p = people[i];
            var profile = new PhotographerProfile
            {
                Id = Guid.NewGuid(), UserId = p.Item9, Slug = p.Item1, DisplayName = p.Item2,
                LegalBusinessName = p.Item2 + " Photography", BusinessId = $"{1234560 + i}-{i}",
                City = p.Item3, ServiceRadiusKm = 80, Languages = i % 2 == 0 ? "Finnish, English" : "Finnish, English, Swedish",
                Biography = p.Item7, Specialties = p.Item8, Style = p.Item4, YearsExperience = 4 + i,
                IsVerified = i != 7, IsApproved = true, Rating = p.Item5, ReviewCount = p.Item6,
                PortraitUrl = $"https://images.unsplash.com/photo-{imageIds[(i + 4) % imageIds.Length]}?auto=format&fit=crop&w=800&q=85"
            };
            for (var j = 0; j < 5; j++)
                profile.Portfolio.Add(new PortfolioItem
                {
                    Id = Guid.NewGuid(), SortOrder = j,
                    ImageUrl = $"https://images.unsplash.com/photo-{imageIds[(i + j) % imageIds.Length]}?auto=format&fit=crop&w=1400&q=85",
                    AltText = $"{p.Item2} portfolio photograph {j + 1}"
                });
            var reviewNames = new[] { "Emma", "Ville", "Noora" };
            var reviewBodies = new[]
            {
                "Communication was clear and the gallery arrived on schedule.",
                "We felt comfortable throughout the session and the photographs look natural.",
                "Good planning, reliable arrival, and a consistent final set."
            };
            for (var j = 0; j < 3; j++)
                profile.Reviews.Add(new Review { Id = Guid.NewGuid(), CustomerName = reviewNames[j], Rating = j == 1 && i % 3 == 0 ? 4 : 5, Body = reviewBodies[j], CreatedAtUtc = DateTimeOffset.UtcNow.AddDays(-10 - i * 8 - j) });
            profiles.Add(profile);
        }
        db.PhotographerProfiles.AddRange(profiles);

        ServiceCategory Cat(string slug) => categories.Single(x => x.Slug == slug);
        var packageTemplates = new[]
        {
            ("Wedding Essential", "Four hours, one photographer, at least 250 edited photographs, online gallery, delivery within four weeks.", 79000, 240, "weddings"),
            ("Wedding Full Day", "Eight hours, one photographer, at least 500 edited photographs, planning call, online gallery, delivery within four weeks.", 149000, 480, "weddings"),
            ("Wedding Story", "Twelve hours, two photographers for six hours, at least 700 edited photographs, planning call, online gallery, and €200 album credit.", 229000, 720, "weddings"),
            ("Engagement", "90 minutes and 40 edited photographs.", 32000, 90, "engagements"),
            ("Proposal", "Planning help, 90 minutes, and 50 edited photographs.", 39000, 90, "proposals"),
            ("Family Session", "60 minutes and 30 edited photographs.", 24000, 60, "families"),
            ("Graduation Session", "45 minutes and 20 edited photographs.", 22000, 45, "graduations"),
            ("Private Event", "Three hours and 150 edited photographs.", 59000, 180, "private-events"),
            ("Company Half Day", "Four hours and 100 edited photographs with commercial web rights.", 75000, 240, "company-events")
        };
        var packages = new List<Package>();
        for (var i = 0; i < profiles.Count; i++)
        {
            var templates = packageTemplates.Where((_, index) => index % profiles.Count == i).ToList();
            if (templates.Count == 0) templates.Add(packageTemplates[i % packageTemplates.Length]);
            if (i < 4) templates.Add(packageTemplates[(i + 3) % packageTemplates.Length]);
            foreach (var t in templates.Distinct())
            {
                var package = new Package { Id = Guid.NewGuid(), PhotographerProfileId = profiles[i].Id, ServiceCategoryId = Cat(t.Item5).Id, Name = t.Item1, Description = t.Item2, PriceCents = t.Item3 + (i % 3) * 2000, DurationMinutes = t.Item4 };
                profiles[i].Packages.Add(package);
                packages.Add(package);
            }
        }

        db.PackageExtras.AddRange(
            new PackageExtra { Id = Guid.NewGuid(), Name = "Extra hour", PriceCents = 15000 },
            new PackageExtra { Id = Guid.NewGuid(), Name = "Second photographer", PriceCents = 35000 },
            new PackageExtra { Id = Guid.NewGuid(), Name = "72-hour rush delivery", PriceCents = 18000 },
            new PackageExtra { Id = Guid.NewGuid(), Name = "Printed album", PriceCents = 26000 },
            new PackageExtra { Id = Guid.NewGuid(), Name = "Ten extra edited portraits", PriceCents = 9000 });
        db.PlatformSettings.AddRange(
            new PlatformSetting { Id = Guid.NewGuid(), Key = "CommissionPercent", Value = "12" },
            new PlatformSetting { Id = Guid.NewGuid(), Key = "DepositPercent", Value = "30" },
            new PlatformSetting { Id = Guid.NewGuid(), Key = "TravelIncludedKm", Value = "30" },
            new PlatformSetting { Id = Guid.NewGuid(), Key = "TravelPriceCentsPerKm", Value = "65" });
        await db.SaveChangesAsync();

        var statuses = new[] { BookingStatus.Draft, BookingStatus.AwaitingPayment, BookingStatus.Confirmed, BookingStatus.Completed, BookingStatus.Cancelled };
        for (var i = 0; i < 5; i++)
        {
            var package = packages[i];
            var start = DateTimeOffset.UtcNow.AddDays(i + 2).AddHours(8);
            db.Bookings.Add(new Booking
            {
                Id = Guid.NewGuid(), Reference = $"LUMO-DEMO-{1001 + i}", CustomerUserId = customer.Id,
                PhotographerProfileId = package.PhotographerProfileId, PackageId = package.Id,
                EventType = package.Name, Location = profiles[i].City, StartUtc = start,
                EndUtc = start.AddMinutes(package.DurationMinutes), Status = statuses[i],
                PaymentStatus = i is 2 or 3 ? PaymentStatus.Paid : PaymentStatus.Pending,
                PackagePriceCents = package.PriceCents, TotalCents = package.PriceCents,
                DepositCents = (int)Math.Round(package.PriceCents * .30m), BalanceCents = (int)Math.Round(package.PriceCents * .70m)
            });
        }
        await db.SaveChangesAsync();
    }

    private static async Task<AppUser> EnsureUser(UserManager<AppUser> manager, string email, string name, string password, string role)
    {
        var existing = await manager.FindByEmailAsync(email);
        if (existing is not null) return existing;
        var user = new AppUser { Id = Guid.NewGuid(), UserName = email, Email = email, EmailConfirmed = true, DisplayName = name };
        var result = await manager.CreateAsync(user, password);
        if (!result.Succeeded) throw new InvalidOperationException(string.Join(", ", result.Errors.Select(x => x.Description)));
        await manager.AddToRoleAsync(user, role);
        return user;
    }
}
