using Microsoft.EntityFrameworkCore;
using TaskApi.Data;
using TaskApi.Models;
namespace TaskApi.Services;

public record Actor(int Id, bool IsAdmin);

public class TaskService(AppDbContext db, ILogger<TaskService> logger)
{
    private IQueryable<TaskItem> Visible(Actor a) =>
        db.Tasks.Where(t => a.IsAdmin || t.CreatedById == a.Id || t.AssignedToId == a.Id);

    public Task<List<TaskItem>> List(Actor a, string? search, WorkStatus? status, Priority? priority, string? category)
    {
        var q = Visible(a).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(t => t.Title.ToLower().Contains(search.Trim().ToLower()));
        if (status != null) q = q.Where(t => t.Status == status);
        if (priority != null) q = q.Where(t => t.Priority == priority);
        if (!string.IsNullOrWhiteSpace(category)) q = q.Where(t => t.Category == category.Trim());
        return q.OrderBy(t => t.DueDate == null).ThenBy(t => t.DueDate).ThenBy(t => t.Id).ToListAsync();
    }

    public Task<TaskItem?> Get(Actor a, int id) => Visible(a).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<TaskStats> Stats(Actor a) => new(
        await Visible(a).CountAsync(t => t.Status == WorkStatus.Todo),
        await Visible(a).CountAsync(t => t.Status == WorkStatus.InProgress),
        await Visible(a).CountAsync(t => t.Status == WorkStatus.Done));

    public async Task<TaskItem> Create(Actor a, TaskInput input)
    {
        var task = new TaskItem { CreatedById = a.Id, AssignedToId = a.Id };
        await Apply(a, task, input);
        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        logger.LogInformation("User {UserId} created task {TaskId}", a.Id, task.Id);
        return task;
    }

    public async Task<bool> Update(Actor a, int id, TaskInput input)
    {
        var task = await Get(a, id);
        if (task is null) return false;
        await Apply(a, task, input);
        await db.SaveChangesAsync();
        logger.LogInformation("User {UserId} updated task {TaskId}", a.Id, id);
        return true;
    }

    public async Task<bool> Delete(Actor a, int id)
    {
        var task = await Get(a, id);
        if (task is null || (!a.IsAdmin && task.CreatedById != a.Id)) return false;
        db.Tasks.Remove(task);
        await db.SaveChangesAsync();
        logger.LogInformation("User {UserId} deleted task {TaskId}", a.Id, id);
        return true;
    }

    private async Task Apply(Actor a, TaskItem t, TaskInput i)
    {
        // Only admins can assign tasks to other people.
        if (a.IsAdmin && i.AssignedToId != null)
        {
            if (!await db.Users.AnyAsync(u => u.Id == i.AssignedToId)) throw new ArgumentException("Assigned user does not exist.");
            t.AssignedToId = i.AssignedToId;
        }
        t.Title = i.Title.Trim();
        t.Description = i.Description?.Trim();
        t.Category = i.Category.Trim();
        t.Status = i.Status;
        t.Priority = i.Priority;
        t.DueDate = i.DueDate;
    }
}
