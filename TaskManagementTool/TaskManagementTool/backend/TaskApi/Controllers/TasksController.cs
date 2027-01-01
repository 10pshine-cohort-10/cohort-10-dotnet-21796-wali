using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskApi.Models;
using TaskApi.Services;
namespace TaskApi.Controllers;

[ApiController, Authorize]
[Route("api/tasks")]
public class TasksController(TaskService tasks) : ControllerBase
{
    private Actor Me => new(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!), User.IsInRole("Admin"));

    [HttpGet]
    public Task<List<TaskItem>> List(string? search, WorkStatus? status, Priority? priority, string? category) =>
        tasks.List(Me, search, status, priority, category);

    [HttpGet("stats")]
    public Task<TaskStats> Stats() => tasks.Stats(Me);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskItem>> Get(int id) =>
        await tasks.Get(Me, id) is { } task ? task : NotFound();

    [HttpPost]
    public async Task<ActionResult<TaskItem>> Create(TaskInput input)
    {
        var task = await tasks.Create(Me, input);
        return CreatedAtAction(nameof(Get), new { id = task.Id }, task);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, TaskInput input) =>
        await tasks.Update(Me, id, input) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) =>
        await tasks.Delete(Me, id) ? NoContent() : NotFound();
}
