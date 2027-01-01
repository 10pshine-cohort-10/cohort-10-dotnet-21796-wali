using System.ComponentModel.DataAnnotations;
namespace TaskApi.Models;

public class AppUser
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = "User";
}

public class RegisterInput
{
    [Required, StringLength(80)] public string Name { get; set; } = "";
    [Required, EmailAddress, StringLength(200)] public string Email { get; set; } = "";
    [Required, StringLength(100, MinimumLength = 8)] public string Password { get; set; } = "";
}

public record LoginInput([Required] string Email, [Required] string Password);
public record UserDto(int Id, string Name, string Email, string Role);
public record AuthResult(string Token, UserDto User);
public record TaskStats(int Pending, int InProgress, int Completed);
