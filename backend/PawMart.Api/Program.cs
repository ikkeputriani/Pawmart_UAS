using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PawMart.Api.Data;
using PawMart.Api.Models;
using PawMart.Api.Security;

var builder = WebApplication.CreateBuilder(args);
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddDbContext<PawMartDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("PawMart")
        ?? "Data Source=pawmart.db"));
builder.Services.AddSingleton<ApiSessionStore>();
builder.Services.AddCors(options => options.AddPolicy("Angular", policy =>
    policy.WithOrigins("http://localhost:4200", "http://127.0.0.1:4200")
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();
app.UseCors("Angular");
app.UseMiddleware<ApiAuthorizationMiddleware>();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PawMartDbContext>();
    if (db.Database.GetMigrations().Any()) db.Database.Migrate();
    else db.Database.EnsureCreated();

    var hasher = new PasswordHasher<Users>();
    var demoUsers = db.Users.Where(user => user.Username == "admin" || user.Username == "kasir").ToList();
    foreach (var user in demoUsers)
    {
        if (!user.PasswordHash.Contains("seeded.placeholder", StringComparison.Ordinal)) continue;
        var password = user.Username == "admin" ? "admin123" : "kasir123";
        user.PasswordHash = hasher.HashPassword(user, password);
    }
    if (db.ChangeTracker.HasChanges()) db.SaveChanges();
}

app.Run();
