using System;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Back.Domain.Entities;
using Back.Application.Interfaces;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.SignalR.Client;
using Xunit;

namespace Api.IntegrationTests
{
    public class ChatHubIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly string _dbFilePath;

        public ChatHubIntegrationTests(WebApplicationFactory<Program> factory)
        {
            // create a unique LiteDB file under back/data for isolation
            var guid = Guid.NewGuid().ToString("N");
            var dbDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "..", "data"));
            Directory.CreateDirectory(dbDir);
            _dbFilePath = Path.Combine(dbDir, $"test-chat-{guid}.db");

            _factory = factory.WithWebHostBuilder(builder =>
            {
                // override the LiteDbProvider registration to point to our test file
                builder.ConfigureServices(services =>
                {
                    // register a concrete LiteDbProvider using the test file path
                    services.AddSingleton(new Back.Infrastructure.LiteDb.LiteDbProvider($"Filename={_dbFilePath};Connection=Shared"));
                });
            });
        }

        [Fact]
        public async Task SendMessage_ShouldBroadcastAndPersist()
        {
            // Arrange
            var client = _factory.CreateDefaultClient();

            var baseUrl = client.BaseAddress!.ToString().TrimEnd('/');
            var hubUrl = new Uri(baseUrl + "/hubs/chat");

            var connection = new HubConnectionBuilder()
                .WithUrl(hubUrl, options =>
                {
                    options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
                })
                .WithAutomaticReconnect()
                .Build();

            string? receivedUser = null;
            string? receivedText = null;
            string? receivedTimestamp = null;

            connection.On<string, string, string>("ReceiveMessage", (u, t, ts) =>
            {
                receivedUser = u;
                receivedText = t;
                receivedTimestamp = ts;
            });

            await connection.StartAsync();

            // Act
            await connection.InvokeAsync("SendMessage", "integration-user", "hello-integration");

            // small delay to allow processing
            await Task.Delay(500);

            // Assert broadcast
            Assert.Equal("integration-user", receivedUser);
            Assert.Equal("hello-integration", receivedText);
            Assert.False(string.IsNullOrEmpty(receivedTimestamp));

            // Assert persisted via repository
            using var scope = _factory.Services.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IChatRepository>();
            var items = (await repo.GetRecentAsync(10)).ToList();

            Assert.Contains(items, i => i.From == "integration-user" && i.Text == "hello-integration");

            await connection.StopAsync();

            // cleanup test db file
            try
            {
                if (File.Exists(_dbFilePath)) File.Delete(_dbFilePath);
            }
            catch
            {
                // ignore cleanup errors
            }
        }
    }
}
