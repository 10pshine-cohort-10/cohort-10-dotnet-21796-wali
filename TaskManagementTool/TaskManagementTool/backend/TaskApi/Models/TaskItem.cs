using System.ComponentModel.DataAnnotations;
namespace TaskApi.Models;

public enum WorkStatus { Todo, InProgress, Done }
public enum Priority { Low, Medium, High }

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public WorkStatus Status { get; set; }
    public Priority Priority { get; set; }
    public DateOnly? DueDate { get; set; }
    [Required, StringLength(50)] public string Category { get; set; } = "General";
    public int? AssignedToId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedById { get; set; }
}

public class TaskInput
{
    [Required, StringLength(100)] public string Title { get; set; } = "";
    [StringLength(1000)] public string? Description { get; set; }
    public WorkStatus Status { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public DateOnly? DueDate { get; set; }
    [Required, StringLength(50)] public string Category { get; set; } = "General";
    public int? AssignedToId { get; set; }
}
