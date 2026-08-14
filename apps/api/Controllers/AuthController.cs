using System.ComponentModel.DataAnnotations;
using LumoPhotos.Api.Data;
using LumoPhotos.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace LumoPhotos.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(UserManager<AppUser> users, SignInManager<AppUser> signIn, AppDbContext db) : ControllerBase
{
    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await users.FindByEmailAsync(request.Email.Trim());
        if (user is null) return Unauthorized(new ProblemDetails { Title = "Invalid email or password" });
        var result = await signIn.PasswordSignInAsync(user, request.Password, request.RememberMe, lockoutOnFailure: true);
        if (!result.Succeeded) return Unauthorized(new ProblemDetails { Title = result.IsLockedOut ? "Account temporarily locked" : "Invalid email or password" });
        return Ok(await UserResponse(user));
    }

    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var user = new AppUser { Id = Guid.NewGuid(), UserName = request.Email.Trim(), Email = request.Email.Trim(), DisplayName = request.Name.Trim(), EmailConfirmed = true };
        var result = await users.CreateAsync(user, request.Password);
        if (!result.Succeeded) return ValidationProblem(new ValidationProblemDetails(result.Errors.GroupBy(x => x.Code).ToDictionary(x => x.Key, x => x.Select(e => e.Description).ToArray())));
        await users.AddToRoleAsync(user, "Customer");
        db.CustomerProfiles.Add(new CustomerProfile { Id = Guid.NewGuid(), UserId = user.Id });
        await db.SaveChangesAsync();
        await signIn.SignInAsync(user, false);
        return Ok(await UserResponse(user));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var user = await users.GetUserAsync(User);
        return user is null ? Unauthorized() : Ok(await UserResponse(user));
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout() { await signIn.SignOutAsync(); return NoContent(); }

    private async Task<object> UserResponse(AppUser user) => new { user.Id, user.Email, user.DisplayName, Roles = await users.GetRolesAsync(user) };
}

public sealed record LoginRequest([Required, EmailAddress] string Email, [Required] string Password, bool RememberMe);
public sealed record RegisterRequest([Required, StringLength(80)] string Name, [Required, EmailAddress] string Email, [Required, MinLength(10)] string Password);

