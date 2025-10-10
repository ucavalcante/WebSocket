using Back.Api.Hubs;
using Back.Infrastructure.LiteDb;
using Back.Infrastructure.Repositories;
using Back.Application.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// configurar LiteDB connection string (arquivo local)
var liteDbConnection = builder.Configuration.GetValue<string>("LiteDb:ConnectionString") ?? "Filename=chat.db;Connection=Shared";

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
