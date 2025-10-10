using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Back.Application.Interfaces;
using Back.Domain.Entities;
using Back.Infrastructure.LiteDb;
using LiteDB;

namespace Back.Infrastructure.Repositories
{
    /// <summary>
    /// Implementação de <see cref="IChatRepository"/> usando LiteDB como armazenamento.
    /// </summary>
    public class ChatRepositoryLiteDb : IChatRepository
    {
        private readonly LiteDbProvider _provider;
        private const string CollectionName = "chat_messages";

        public ChatRepositoryLiteDb(LiteDbProvider provider)
        {
            _provider = provider;
        }

        /// <summary>
        /// Persiste uma nova mensagem no armazenamento LiteDB.
        /// </summary>
        /// <param name="message">Mensagem a ser adicionada.</param>
        public Task AddAsync(ChatMessage message)
        {
            var col = _provider.GetCollection<ChatMessage>(CollectionName);
            col.Insert(message);
            return Task.CompletedTask;
        }

        /// <summary>
        /// Recupera as mensagens mais recentes, ordenadas por <see cref="ChatMessage.Timestamp"/> decrescentemente.
        /// </summary>
        /// <param name="limit">Número máximo de mensagens a retornar.</param>
        /// <returns>Lista de mensagens ordenadas pela mais recente primeiro.</returns>
        public Task<IEnumerable<ChatMessage>> GetRecentAsync(int limit = 50)
        {
            var col = _provider.GetCollection<ChatMessage>(CollectionName);

            var items = col.FindAll()
                           .OrderByDescending(x => x.Timestamp)
                           .Take(limit)
                           .ToList();

            return Task.FromResult((IEnumerable<ChatMessage>)items);
        }
    }
}