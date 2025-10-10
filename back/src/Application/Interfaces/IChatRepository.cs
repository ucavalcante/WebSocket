using System.Collections.Generic;
using System.Threading.Tasks;
using Back.Domain.Entities;

namespace Back.Application.Interfaces
{
    /// <summary>
    /// Interface de repositório para persistência de mensagens de chat.
    /// </summary>
    public interface IChatRepository
    {
        /// <summary>
        /// Persiste uma nova mensagem de chat.
        /// </summary>
        /// <param name="message">Objeto <see cref="ChatMessage"/> a ser salvo.</param>
        Task AddAsync(ChatMessage message);

        /// <summary>
        /// Recupera as mensagens mais recentes, ordenadas por timestamp decrescente.
        /// </summary>
        /// <param name="limit">Número máximo de mensagens a retornar. Padrão é 50.</param>
        /// <returns>Uma coleção de <see cref="ChatMessage"/>.</returns>
        Task<IEnumerable<ChatMessage>> GetRecentAsync(int limit = 50);
    }
}