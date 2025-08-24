using Microsoft.EntityFrameworkCore;
using TasksApi.Minimal.Data;
using TasksApi.Minimal.Models;

var builder = WebApplication.CreateBuilder(args);

// EF Core (SQLite example)
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite("Data Source=tasks.db"));

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddHttpClient("TaskApi", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]);
});


var app = builder.Build();

// Swagger UI (dev)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    DbInitializer.Seed(db);
}

//Test
// app.MapGet("/health/db", async (AppDbContext db) =>
// {
//     var canConnect = await db.Database.CanConnectAsync();
//     return Results.Ok(new { database = canConnect ? "online" : "offline" });
// });


// Minimal API endpoints
app.MapGet("/api/tasks", async (AppDbContext db) =>
    await db.Tasks.AsNoTracking().ToListAsync());

app.MapGet("/api/tasks/{id:int}", async (int id, AppDbContext db) =>
    await db.Tasks.FindAsync(id) is { } t ? Results.Ok(t) : Results.NotFound());

app.MapPost("/api/tasks", async (TaskItem input, AppDbContext db) =>
{
    db.Tasks.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/tasks/{input.Id}", input);
});

app.MapPut("/api/tasks/{id:int}", async (int id, TaskItem update, AppDbContext db) =>
{
    var entity = await db.Tasks.FindAsync(id);
    if (entity is null) return Results.NotFound();
    entity.Title = update.Title;
    entity.Description = update.Description;
    entity.DueDate = update.DueDate;
    entity.Category = update.Category;
    entity.Status = update.Status;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/tasks/{id:int}", async (int id, AppDbContext db) =>
{
    var entity = await db.Tasks.FindAsync(id);
    if (entity is null) return Results.NotFound();
    db.Remove(entity);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

//Filtering with LINQ
app.MapGet("/api/tasks/status/{status}", async (string status, AppDbContext db) =>
{
    if (!Enum.TryParse<TasksApi.Minimal.Models.TaskStatus>(status, true, out var parsedStatus))
        return Results.BadRequest($"Invalid status '{status}'. Allowed values: {string.Join(", ", Enum.GetNames(typeof(TasksApi.Minimal.Models.TaskStatus)))}");

    var results = await db.Tasks.Where(t => t.Status == parsedStatus).ToListAsync();
    return Results.Ok(results);
});


app.MapGet("/api/tasks/category/{category}", async (string category, AppDbContext db) =>
    await db.Tasks.Where(t => t.Category == category).ToListAsync());

app.MapGet("/api/tasks/overdue", async (AppDbContext db) =>
    await db.Tasks
        .Where(t => t.DueDate < DateTime.UtcNow && t.Status != TasksApi.Minimal.Models.TaskStatus.Done)
        .ToListAsync());


app.MapGet("/api/tasks/upcoming", async (AppDbContext db) =>
    await db.Tasks.Where(t => t.DueDate >= DateTime.UtcNow && t.DueDate <= DateTime.UtcNow.AddDays(7))
                  .ToListAsync());

//Unified
app.MapGet("/api/tasks/filter", async (string? status, string? category, DateTime? dueBefore, AppDbContext db) =>
{
    var query = db.Tasks.AsQueryable();

    if (!string.IsNullOrWhiteSpace(status) &&
        Enum.TryParse<TasksApi.Minimal.Models.TaskStatus>(status, true, out var parsedStatus))
    {
        query = query.Where(t => t.Status == parsedStatus);
    }

    if (!string.IsNullOrWhiteSpace(category))
        query = query.Where(t => t.Category == category);

    if (dueBefore.HasValue)
        query = query.Where(t => t.DueDate <= dueBefore.Value);

    return await query.ToListAsync();
});

app.Run();