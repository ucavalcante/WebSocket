# Backend (dotnet)

Estrutura do backend para o projeto de estudo.

Projetos sugeridos:
- Domain (classlib)
- Application (classlib)
- Infrastructure (classlib)
- Api (webapi)

Comandos para gerar o esqueleto (exemplo):

```bash
mkdir -p back/src
cd back/src
dotnet new sln -n BackendSolution
dotnet new webapi -n Api -f net9.0
dotnet new classlib -n Domain -f net9.0
dotnet new classlib -n Application -f net9.0
dotnet new classlib -n Infrastructure -f net9.0
dotnet sln BackendSolution.sln add Api/Api.csproj Domain/Domain.csproj Application/Application.csproj Infrastructure/Infrastructure.csproj
```
 
Instalação do pacote NuGet (exemplo):

```bash
 cd back/src/Api
 dotnet add package LiteDB
```

Configuração rápida e execução

No `Program.cs` registramos `LiteDbProvider` com a connection string padrão `Filename=chat.db;Connection=Shared`.

Para executar a API de exemplo:

```bash
 cd back/src/Api
 dotnet run
```