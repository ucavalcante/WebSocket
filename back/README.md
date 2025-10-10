# Backend (API .NET 9)

Projeto backend com camadas Domain / Application / Infrastructure e o projeto `Api` expondo o Hub SignalR.

Como rodar localmente

```bash
cd back/src/Api
dotnet run
```

Notas importantes
- O Hub principal está em `/hubs/chat` (veja `back/src/Api/Hubs/ChatHub.cs`).
- A implementação atual usa LiteDB para persistência local. A dependência foi atualizada para `LiteDB` v5.0.21.
- Os arquivos de dados locais (ex.: `chat.db` ou `test-chat-<guid>.db`) ficam em `back/data/` e esse diretório está ignorado por padrão (`back/.gitignore`).

Testes

Executar todos os testes do backend (inclui testes de integração que usam um arquivo LiteDB isolado):

```bash
cd back
dotnet test
```

Recomendações
- Não comitar os arquivos em `back/data/`.
- Para produção, considere migrar para SQLite + EF Core.
