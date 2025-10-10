using LiteDB;
using System;

namespace Back.Infrastructure.LiteDb
{
    /// <summary>
    /// Fornece uma instância de <see cref="LiteDatabase"/> para uso pela camada Infrastructure.
    /// </summary>
    public class LiteDbProvider : IDisposable
    {
        private readonly LiteDatabase _db;

        /// <summary>
        /// Cria um novo provider usando a connection string/filename informada.
        /// Exemplo de connection string: "Filename=myapp.db;Connection=Shared".
        /// </summary>
        /// <param name="databasePath">Connection string do LiteDB.</param>
        public LiteDbProvider(string databasePath)
        {
            // exemplo: "Filename=myapp.db;Connection=Shared"
            _db = new LiteDatabase(databasePath);
        }

        /// <summary>
        /// Retorna a coleção tipada pelo nome informado.
        /// </summary>
        /// <typeparam name="T">Tipo da entidade armazenada.</typeparam>
        /// <param name="name">Nome da coleção.</param>
        /// <returns>Instância de <see cref="ILiteCollection{T}"/>.</returns>
        public ILiteCollection<T> GetCollection<T>(string name) => _db.GetCollection<T>(name);

        /// <summary>
        /// Fecha a instância de <see cref="LiteDatabase"/>.
        /// </summary>
        public void Dispose()
        {
            _db?.Dispose();
        }
    }
}