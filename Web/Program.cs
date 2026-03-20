using Domain;
using Application.Interfaces;
using Infrastructure.Data;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configure EF Core DbContext (uses a file-based Sqlite DB by default)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=cleanarch.db"));

// Register EF repository
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

var app = builder.Build();

app.MapGet("/", () => Results.Ok("Clean Architecture Web UI"));

app.MapGet("/entities", async (IRepository<Entity> repo) =>
{
    var items = await repo.ListAsync();
    return Results.Ok(items);
});

app.MapPost("/entities", async (Entity entity, IRepository<Entity> repo) =>
{
    await repo.AddAsync(entity);
    return Results.Created($"/entities/{entity.Id}", entity);
});

app.Run();
