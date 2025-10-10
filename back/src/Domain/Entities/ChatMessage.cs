using System;

namespace Back.Domain.Entities
{
    /// <summary>
    /// Representa uma mensagem de chat que será persistida no banco (LiteDB).
    /// </summary>
    public class ChatMessage
    {
        /// <summary>
        /// Identificador único da mensagem.
        /// </summary>
        public string Id { get; set; } = Guid.NewGuid().ToString();

        /// <summary>
        /// Nome/identificador do remetente da mensagem.
        /// </summary>
        public string From { get; set; } = string.Empty;

        /// <summary>
        /// Conteúdo textual da mensagem.
        /// </summary>
        public string Text { get; set; } = string.Empty;

        /// <summary>
        /// Timestamp UTC da criação da mensagem.
        /// </summary>
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}