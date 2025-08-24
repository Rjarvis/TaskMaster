using Microsoft.EntityFrameworkCore;
using TasksApi.Minimal.Models;

namespace TasksApi.Minimal.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
}