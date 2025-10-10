# Infrastructure (LiteDB helpers)

Este diretório contém uma implementação simples de persistência usando LiteDB.

Arquivos importantes

- `LiteDbProvider.cs` - wrapper que gerencia a instância de `LiteDatabase`.
- `Repositories/ChatRepositoryLiteDb.cs` - implementação de `IChatRepository` usando LiteDB.

Instalação do pacote NuGet (exemplo):

```bash
cd back/src/Api
dotnet add package LiteDB
```

Notas:
- Em um projeto real, registre `LiteDbProvider` como singleton no DI e `ChatRepositoryLiteDb` como scoped/transient conforme necessário.
- Para multi-processo, atente para a política de conexão (use `Filename=...;Connection=Shared`).
