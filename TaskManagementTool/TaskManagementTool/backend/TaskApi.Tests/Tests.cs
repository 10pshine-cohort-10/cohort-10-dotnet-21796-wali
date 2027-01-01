using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.IdentityModel.Tokens;
using TaskApi.Controllers;
using TaskApi.Data;
using TaskApi.Models;
using TaskApi.Services;
using Xunit;

public class Tests
{
    private readonly AppDbContext db = new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
    private TaskService Tasks => new(db, NullLogger<TaskService>.Instance);
    private AuthService Auth => new(db, new SymmetricSecurityKey(RandomNumberGenerator.GetBytes(32)), NullLogger<AuthService>.Instance);
    private static RegisterInput Person(string email) => new() { Name = "Test", Email = email, Password = "password123" };

    [Fact]
    public async Task Register_FirstIsAdmin_AndDuplicateIsRejected()
    {
        Assert.Equal("Admin", (await Auth.Register(Person("a@x.com")))!.User.Role);
        Assert.Equal("User", (await Auth.Register(Person("b@x.com")))!.User.Role);
        Assert.Null(await Auth.Register(Person("A@x.com")));
    }

    [Fact]
    public async Task Login_ChecksPassword()
    {
        await Auth.Register(Person("a@x.com"));
        Assert.NotNull(await Auth.Login(new LoginInput("a@x.com", "password123")));
        Assert.Null(await Auth.Login(new LoginInput("a@x.com", "wrong")));
    }

    [Fact]
    public async Task Users_OnlySeeTheirOwnTasks_AdminSeesAll()
    {
        await Tasks.Create(new Actor(2, false), new TaskInput { Title = "Private" });
        Assert.Empty(await Tasks.List(new Actor(3, false), null, null, null, null));
        Assert.Single(await Tasks.List(new Actor(1, true), null, null, null, null));
    }

    [Fact]
    public async Task DataAccess_SavesTask()
    {
        await Tasks.Create(new Actor(1, false), new TaskInput { Title = " Save me " });
        Assert.Equal("Save me", (await db.Tasks.SingleAsync()).Title);
    }

    [Fact]
    public async Task Controller_MissingTask_ReturnsNotFound()
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "1")]));
        var controller = new TasksController(Tasks)
        { ControllerContext = new() { HttpContext = new DefaultHttpContext { User = user } } };
        Assert.IsType<NotFoundResult>(await controller.Delete(99));
    }
}
