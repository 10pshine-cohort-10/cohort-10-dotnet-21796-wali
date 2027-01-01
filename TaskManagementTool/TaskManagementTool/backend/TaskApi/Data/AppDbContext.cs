using Microsoft.EntityFrameworkCore;
using TaskApi.Models;
namespace TaskApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();
        model.Entity<AppUser>().Property(u => u.Email).HasMaxLength(200);
        var task = model.Entity<TaskItem>();
        task.Property(t => t.Title).HasMaxLength(100);
        task.Property(t => t.Description).HasMaxLength(1000);
        task.Property(t => t.Category).HasMaxLength(50);
        task.HasOne<AppUser>().WithMany().HasForeignKey(t => t.CreatedById).OnDelete(DeleteBehavior.Restrict);
        task.HasOne<AppUser>().WithMany().HasForeignKey(t => t.AssignedToId).OnDelete(DeleteBehavior.Restrict);
    }
}
