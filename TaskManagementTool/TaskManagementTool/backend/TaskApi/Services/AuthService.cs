using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using TaskApi.Data;
using TaskApi.Models;
namespace TaskApi.Services;

public class AuthService(AppDbContext db, SymmetricSecurityKey key, ILogger<AuthService> logger)
{
    private readonly PasswordHasher<AppUser> hasher = new();

    public async Task<AuthResult?> Register(RegisterInput input)
    {
        var email = input.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email)) return null;
        // The first account becomes the admin.
        var user = new AppUser { Name = input.Name.Trim(), Email = email, Role = await db.Users.AnyAsync() ? "User" : "Admin" };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync();
        logger.LogInformation("User {UserId} registered as {Role}", user.Id, user.Role);
        return Sign(user);
    }

    public async Task<AuthResult?> Login(LoginInput input)
    {
        var email = input.Email.Trim().ToLowerInvariant();
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
        {
            logger.LogWarning("Failed login attempt");
            return null;
        }
        logger.LogInformation("User {UserId} logged in", user.Id);
        return Sign(user);
    }

    private AuthResult Sign(AppUser u)
    {
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()), new Claim(ClaimTypes.Role, u.Role)]),
            Expires = DateTime.UtcNow.AddHours(8),
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        });
        return new AuthResult(token, new UserDto(u.Id, u.Name, u.Email, u.Role));
    }
}
