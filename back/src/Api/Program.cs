using Back.Api.Hubs;
using Back.Infrastructure.LiteDb;
using Back.Infrastructure.Repositories;
using Back.Application.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// configurar LiteDB connection string (arquivo local)
// default LiteDB path: place DB file under back/data to keep it out of source control
var defaultDbPath = Path.Combine(builder.Environment.ContentRootPath, "../data/chat.db");
var liteDbConnection = builder.Configuration.GetValue<string>("LiteDb:ConnectionString") ?? $"Filename={defaultDbPath};Connection=Shared";

// registrar LiteDbProvider como singleton
builder.Services.AddSingleton(new LiteDbProvider(liteDbConnection));

// registrar repositório
builder.Services.AddScoped<IChatRepository, ChatRepositoryLiteDb>();

builder.Services.AddSignalR();

// CORS para permitir frontend local
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();
app.UseCors();

app.MapHub<ChatHub>("/hubs/chat");

app.MapGet("/", () => "Backend running");

app.Run();

// Expose the Program class for integration tests (WebApplicationFactory)
public partial class Program { }
