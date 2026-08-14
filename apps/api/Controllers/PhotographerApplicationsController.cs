using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using System.Text.Json;
using LumoPhotos.Api.Data;
using LumoPhotos.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LumoPhotos.Api.Controllers;

[ApiController]
[Route("api/photographer-applications")]
public sealed class PhotographerApplicationsController(AppDbContext db) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Submit(ApplicationRequest request, CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var application = new PhotographerApplication
        {
            Id = Guid.NewGuid(), UserId = userId, Status = "Pending",
            SubmissionJson = JsonSerializer.Serialize(request), SubmittedAtUtc = DateTimeOffset.UtcNow
        };
        db.PhotographerApplications.Add(application);
        db.AuditEvents.Add(new AuditEvent { Id = Guid.NewGuid(), ActorUserId = userId, Action = "PhotographerApplicationSubmitted", Target = application.Id.ToString(), Reason = "New application" });
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new { application.Id, application.Status });
    }
}

public sealed record ApplicationRequest(
    [Required, StringLength(80)] string DisplayName,
    [Required, StringLength(120)] string LegalBusinessName,
    [Required, StringLength(20)] string BusinessId,
    [Required, StringLength(80)] string City,
    [Range(10, 500)] int ServiceRadiusKm,
    [Required, StringLength(120)] string Languages,
    [Required, StringLength(1200, MinimumLength = 40)] string Biography,
    [Required, StringLength(200)] string Specialties,
    [Range(0, 70)] int YearsExperience);

