using BankAPI.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors();

// Dependency Injection
builder.Services.AddScoped<DatabaseHelper>();

var app = builder.Build();

app.UseCors(policy =>
    policy.AllowAnyOrigin()
          .AllowAnyHeader()
          .AllowAnyMethod());

app.MapGet("/", () =>
{
    return "Bank API Running";
});

app.MapGet("/api/accounts", (DatabaseHelper db) =>
{
    return db.GetAllAccounts();
});

app.Run();