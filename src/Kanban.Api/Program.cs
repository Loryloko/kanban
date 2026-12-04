using Kanban.Domain.Entities;
using Kanban.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<KanbanDbContext>();
    if (!db.Users.Any())
    {
        db.Users.Add(new User { Email = "test@test.it", PasswordHash = "temp" });
        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();