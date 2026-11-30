using Microsoft.EntityFrameworkCore;
using WantWait.Api.Data;
using WantWait.Api.Waiting;

var builder = WebApplication.CreateBuilder(args);

// Resolve the connection string from configuration at runtime so tests can override it.
builder.Services.AddDbContext<WantWaitDbContext>((sp, o) =>
    o.UseSqlite(sp.GetRequiredService<IConfiguration>().GetConnectionString("WantWait")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<WaitingPolicy>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WantWaitDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
