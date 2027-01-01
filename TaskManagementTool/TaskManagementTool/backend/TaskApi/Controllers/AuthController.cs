using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskApi.Data;
using TaskApi.Models;
using TaskApi.Services;
namespace TaskApi.Controllers;

[ApiController]
[Route("api")]
public class AuthController(AuthService auth, AppDbContext db) : ControllerBase
{
    [HttpPost("auth/register")]
    public async Task<ActionResult<AuthResult>> Register(RegisterInput input) =>
        await auth.Register(input) is { } result ? result : Conflict(new { title = "That email is already registered." });

    [HttpPost("auth/login")]
    public async Task<ActionResult<AuthResult>> Login(LoginInput input) =>
        await auth.Login(input) is { } result ? result : Unauthorized(new { title = "Wrong email or password." });

    [Authorize, HttpGet("users/me")]
    public async Task<ActionResult<UserDto>> Me()
    {
        var u = await db.Users.FindAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
        return u is null ? NotFound() : new UserDto(u.Id, u.Name, u.Email, u.Role);
    }

    [Authorize(Roles = "Admin"), HttpGet("users")]
    public Task<List<UserDto>> Users() =>
        db.Users.Select(u => new UserDto(u.Id, u.Name, u.Email, u.Role)).ToListAsync();
}
