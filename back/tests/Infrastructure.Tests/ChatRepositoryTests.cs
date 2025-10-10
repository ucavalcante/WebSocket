using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Back.Domain.Entities;
using Back.Infrastructure.LiteDb;
using Back.Infrastructure.Repositories;
using Xunit;

namespace Infrastructure.Tests
{
    public class ChatRepositoryTests
    {
        [Fact]
        public async Task AddAndGetRecent_ShouldReturnInsertedMessage()
        {
            // usar arquivo temporário para o banco
            var tmpFile = Path.GetTempFileName();
            File.Delete(tmpFile); // LiteDB espera um caminho vazio
            var conn = $"Filename={tmpFile};Connection=Shared";

            using var provider = new LiteDbProvider(conn);
            var repo = new ChatRepositoryLiteDb(provider);

            var msg = new ChatMessage { From = "tester", Text = "hello" };
            await repo.AddAsync(msg);

            var items = (await repo.GetRecentAsync(10)).ToList();

            Assert.Single(items);
            Assert.Equal("tester", items[0].From);
            Assert.Equal("hello", items[0].Text);
        }
    }
}
