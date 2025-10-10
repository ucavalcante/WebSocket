# Projeto de Estudos: WebSocket (Angular 20 standalone + .NET 9)

Este repositório é um projeto de estudo para aprender WebSockets/SignalR usando uma arquitetura limpa (Clean Architecture).

Objetivos
- Implementar um backend em .NET 9 organizado com Clean Architecture.
- Implementar um frontend em Angular 20 usando Standalone Components.
- Comunicar frontend e backend via WebSocket usando SignalR.
- Manter o projeto simples, testável e fácil de estender para estudos.

Stacks principais
- Backend: .NET 9 (C#), SignalR, Clean Architecture (Domain / Application / Infrastructure / API)
- Frontend: Angular 20 (Standalone Components), TypeScript, @microsoft/signalr

Visão geral da arquitetura

O projeto segue os princípios da Clean Architecture:

- Domain: entidades, value objects e interfaces de repositório (sem dependências externas).
- Application: casos de uso (services) que orquestram regras de negócio.
- Infrastructure: implementações concretas (EF Core, repositórios, serviços externos, Hubs SignalR).
- API / Presentation: camada exposta (controllers, minimal APIs, endpoints HTTP/SignalR).

Estrutura sugerida de pastas

Uma estrutura sugerida (pode ser adaptada):

- back/
	- src/
		- Domain/           # Entidades, agregados, interfaces
		- Application/      # Casos de uso, DTOs, interfaces de serviços
		- Infrastructure/   # EF Core, Repositórios, serviços externos, Hubs
		- Api/              # Projeto WebAPI com controllers/minimal API e Hubs (SignalR)
	- tests/              # Testes unitários e de integração

- front/
	- src/
		- app/
			- components/     # Standalone components
			- services/       # Serviços Angular (ex: SignalRService)
			- pages/          # Páginas (standalone)
		- assets/
	- e2e/                # Testes end-to-end (opcional)

Design de comunicação em tempo real (SignalR)

- No backend: usar SignalR Hub(s) para comunicação em tempo real. Exemplo: `ChatHub` com métodos como `SendMessage`.
- No frontend: usar a biblioteca oficial `@microsoft/signalr` para criar e gerenciar a `HubConnection`.
- Exchange de dados: usar DTOs simples e versionáveis (ex: { from, text, timestamp }).

Comandos básicos para criar o esqueleto

Requisitos locais
- .NET 9 SDK instalado
- Node.js (>=18 recomendado)
- Angular CLI (opcional, pode usar npx)

Backend (.NET 9)

1) Criar solução e projetos (exemplo):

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

2) Adicionar SignalR no projeto API (se necessário):

```bash
cd Api
dotnet add package Microsoft.AspNetCore.SignalR
dotnet add package Microsoft.AspNetCore.SignalR.Core
```

3) Exemplo mínimo de `Program.cs` para registrar SignalR e CORS:

```csharp
builder.Services.AddCors(options =>
{
		options.AddDefaultPolicy(policy =>
		{
				policy.WithOrigins("http://localhost:4200")
							.AllowAnyHeader()
							.AllowAnyMethod()
							.AllowCredentials();
		});
});

builder.Services.AddSignalR();

var app = builder.Build();
app.UseCors();

app.MapHub<ChatHub>("/hubs/chat");
```

4) Exemplo simples de `ChatHub`:

```csharp
public class ChatHub : Hub
{
		public async Task SendMessage(string user, string message)
		{
				await Clients.All.SendAsync("ReceiveMessage", user, message, DateTime.UtcNow);
		}
}
```

Frontend (Angular 20 - Standalone)

1) Criar o projeto Angular (exemplo com Angular CLI via npx):

```bash
npx -p @angular/cli ng new front --standalone --routing=false --style=scss
cd front
npm install @microsoft/signalr
```

2) Serviço Angular para SignalR (ex: `SignalrService`):

```ts
import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';

@Injectable({ providedIn: 'root' })
export class SignalrService {
	private hubConnection?: signalR.HubConnection;

	startConnection() {
		this.hubConnection = new signalR.HubConnectionBuilder()
			.withUrl('https://localhost:5001/hubs/chat')
			.withAutomaticReconnect()
			.build();

		return this.hubConnection.start();
	}

	onReceiveMessage(callback: (user: string, message: string, timestamp: string) => void) {
		this.hubConnection?.on('ReceiveMessage', (user, message, timestamp) => {
			callback(user, message, timestamp);
		});
	}

	sendMessage(user: string, message: string) {
		return this.hubConnection?.invoke('SendMessage', user, message);
	}
}
```

3) Usar componentes standalone: criar componentes com `standalone: true` e importar `SignalrService`.

Exemplo rápido de uso no componente:

```ts
// em um componente standalone
constructor(private signalr: SignalrService) {
	this.signalr.startConnection().then(() => {
		this.signalr.onReceiveMessage((user, message, ts) => {
			// atualizar UI
		});
	});
}

send(msg: string) { this.signalr.sendMessage('me', msg); }
```

CORS e credenciais

SignalR exige configuração correta de CORS no servidor e `AllowCredentials` ativado quando o cliente está em outro host/porta. No exemplo acima, permitimos `http://localhost:4200`.

Ambientes e variáveis

- No frontend, mantenha a URL do Hub em `environment.ts` / `environment.prod.ts`.
- No backend, configure portas e URLs em `appsettings.Development.json` ou variáveis de ambiente.

Escolha de banco de dados (LiteDB vs SQLite)

Para um projeto pequeno de estudo, duas opções embutidas válidas são LiteDB (document store embutido) e SQLite (banco relacional embutido, geralmente usado com EF Core). Abaixo um resumo prático para ajudar a escolher:

LiteDB (embutido, NoSQL)
Pros:
- Simples de usar — API direta para armazenar documentos no arquivo .db (boa curva de aprendizado).
- Zero-config: não precisa de servidor e nem EF Core; ideal para protótipos e dados documentais.
- Leve e rápida para operações simples de leitura/gravação.

Contras:
- Modelo de documento (NoSQL): menos suporte a consultas SQL complexas e relacionamentos sofisticados.
- Menos ferramentas/maturidade no ecossistema comparado ao SQLite/EF Core.
- Concurrency/escala: para cargas maiores ou multi-processo pode exigir atenção (bloqueio de arquivo).

Pacote NuGet (exemplo):
```
dotnet add package LiteDB
```

Quando usar LiteDB: se o objetivo for prototipar rapidamente, armazenar objetos/documentos simples e evitar a sobrecarga do EF Core.

SQLite (embutido, relacional) + EF Core
Pros:
- Banco relacional comprovado, ACID e bom suporte a concorrência quando usado com WAL.
- Ferramentas maduras (migrates, EF Core) e compatibilidade com SQL — facilita consultas complexas.
- Permite, no futuro, migrar para outro RDBMS com pouco esforço alterando provider e string de conexão.
- Melhor integração com práticas comuns de Clean Architecture (repositorios + EF Core como implementação na camada Infrastructure).

Contras:
- Requer usar EF Core (ou escrever SQL manual), o que adiciona alguma complexidade e dependências.
- Overhead adicional para um protótipo muito pequeno comparado ao LiteDB.

Pacotes NuGet (exemplo):
```
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
```

Quando usar SQLite: se você quer consultas ricas, migrações, integridade relacional e uma trajetória clara para escalar para um RDBMS maior — é a escolha mais flexível e alinhada com aplicações reais.

Recomendação
- Para este projeto de estudo eu recomendo começar com SQLite + EF Core: traz boas práticas (migrations, repositórios), integra-se naturalmente na camada `Infrastructure` da Clean Architecture e facilita a experimentação com autenticação/autorização, consultas e testes. Use LiteDB apenas se o objetivo for prototipagem extremamente rápida com um modelo de dados documental e sem necessidade de SQL.

Notas práticas
- Se escolher SQLite, use migrations (dotnet ef migrations) e configure a string de conexão em `appsettings.Development.json`.
- Se escolher LiteDB, mantenha um wrapper/repositório na camada Infrastructure para isolar o detalhe de persistência do Application/Domain.


Contrato de mensagens (exemplo)

Usar DTOs simples e versionáveis:

```ts
interface ChatMessage {
	from: string;
	text: string;
	timestamp: string; // ISO
}
```

Boas práticas e pontos de estudo

- Separar responsabilidades: não coloque lógica de negócios no Hub; o Hub deve chamar a camada Application.
- Escrever testes unitários para serviços da Application e testes de integração para Hubs.
- Estudar autenticação em SignalR (JWT via headers ou query string) e autorização nos métodos do Hub.
- Implementar reconexão e tratamento de erro no cliente Angular.

Como rodar (exemplo local)

Backend (da raiz do repo):

```bash
cd back/src/Api
dotnet run
```

Frontend:

```bash
cd front
npm install
ng serve --open
```

Próximos passos sugeridos
- Gerar os esqueleto dos projetos (.NET + Angular) e commits iniciais.
- Criar exemplo completo de Hub e componente Angular com mensagens e reconexão automática.
- Adicionar scripts de testes e CI básico.

Se quiser, eu crio os arquivos e o esqueleto do projeto automaticamente — diga qual próximo passo prefere e eu executo.