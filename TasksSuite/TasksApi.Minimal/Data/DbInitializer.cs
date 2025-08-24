using TasksApi.Minimal.Models;


namespace TasksApi.Minimal.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        if (db.Tasks.Any()) return; // Already seeded

        db.Tasks.AddRange(
            new TaskItem
            {
                Title = "Demo Task 1",
                Description = "This is a sample seeded task",
                DueDate = DateTime.UtcNow.AddDays(2),
                Category = "General",
                Status = Models.TaskStatus.New
            },
            new TaskItem
            {
                Title = "Overdue Task",
                Description = "This task is overdue",
                DueDate = DateTime.UtcNow.AddDays(-1),
                Category = "Work",
                Status = Models.TaskStatus.Blocked
            }
        );

        db.SaveChanges();
    }
}
