using System.Threading.Tasks;
using Back.Application.Interfaces;
using Back.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Back.Api.Hubs
{
    /// <summary>
    /// Hub SignalR responsável por receber mensagens do cliente, persistir via repositório
    /// e distribuir eventos para os clientes conectados.
    /// </summary>
    public class ChatHub : Hub
    {
        private readonly IChatRepository _chatRepository;

        public ChatHub(IChatRepository chatRepository)
        {
            _chatRepository = chatRepository;
        }

        /// <summary>
        /// Recebe uma mensagem do cliente, persiste e retransmite para todos os clientes.
        /// </summary>
        /// <param name="user">Nome/identificador do remetente.</param>
        /// <param name="message">Conteúdo da mensagem.</param>
        public async Task SendMessage(string user, string message)
        {
            var chat = new ChatMessage
            {
                From = user,
                Text = message
            };

            await _chatRepository.AddAsync(chat);

            await Clients.All.SendAsync("ReceiveMessage", chat.From, chat.Text, chat.Timestamp);
        }

        /// <summary>
        /// Solicita as mensagens mais recentes e envia de volta para o cliente que fez a chamada.
        /// Usado para sincronizar histórico quando um cliente conecta.
        /// </summary>
        /// <param name="limit">Quantidade máxima de mensagens a retornar.</param>
        public async Task GetRecent(int limit)
        {
            var items = await _chatRepository.GetRecentAsync(limit);
            await Clients.Caller.SendAsync("RecentMessages", items);
        }
    }
}