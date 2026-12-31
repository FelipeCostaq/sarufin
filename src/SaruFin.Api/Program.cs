using Microsoft.EntityFrameworkCore;
using SaruFin.Application.Services;
using SaruFin.Infrastructure;
using SaruFin.Infrastructure.Identity;
using SaruFin.Infrastructure.Persistence;
using Scalar.AspNetCore;

DotNetEnv.Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddInfrastructure("Data Source=sarufin.db", builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<WalletService>();
builder.Services.AddScoped<FixedIncomeService>();

builder.Services.AddIdentityApiEndpoints<ApplicationUser>(o => o.User.RequireUniqueEmail = true).AddEntityFrameworkStores<AppDbContext>();

var app = builder.Build();

// Bloco de código temporário para população artificial do banco de dados.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
