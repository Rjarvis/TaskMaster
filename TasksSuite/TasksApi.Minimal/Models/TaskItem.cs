namespace TasksApi.Minimal.Models;

public enum TaskStatus { New, InProgress, Done, Blocked }//The states of a task

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;//The ! at the end of default suppresses the warning in the compiler
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Category { get; set; }
    public TaskStatus Status { get; set; } = TaskStatus.New;
}