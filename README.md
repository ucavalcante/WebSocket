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
> ⚠️ Este repositório é material de estudo e não deve ser usado em produção.

## Sobre este repositório
Projeto de estudo que integra um backend .NET 9 (SignalR) com um frontend Angular 20 (standalone components) seguindo princípios de Clean Architecture.

Resumo rápido
- Backend: solução em `back/` com projetos em `back/src/` (Api, Domain, Application, Infrastructure).
- Frontend: código em `front/` (app + assets).
- Testes .NET: em `back/tests/` (inclui testes de integração para o Hub).

Status atual e notas importantes
- O backend usa LiteDB como armazenamento local para protótipos. Atualizamos a dependência para `LiteDB` v5.0.21 para mitigar um advisory conhecido.
- O arquivo de dados do LiteDB fica em `back/data/` (esse diretório está em `.gitignore`).

Requisitos
- .NET 9 SDK
- Node.js (22.x LTS recomendado) — o frontend usa Angular 20 e o workflow CI foi configurado para Node 22 (LTS)
- npm (ou pnpm/yarn)

Como rodar localmente

1) Backend

```bash
cd back/src/Api
dotnet run
```

O backend expõe o Hub em `/hubs/chat` e, por padrão neste repo, escuta em `http://localhost:5000`.

2) Frontend (opcional — para testar UI)

```bash
cd front
npm install
npm start
# ou: ng serve --open
```

3) Smoke test (verifica roundtrip SignalR sem abrir a UI)

```bash
# a partir da raiz do repo
node front/scripts/smoke.mjs
```

Testes

Executar testes .NET (inclui integração):

```bash
cd back
dotnet test
```

Notas de desenvolvimento
- A URL do Hub no frontend está centralizada em `front/src/environments/environment.ts`.
- Arquivos de dados locais ficam em `back/data/` e não são comitados.
- Se pretende levar o projeto para produção, recomendo migrar para SQLite + EF Core ou outro banco suportado adequadamente.

Contribuições
- Pull requests e issues são bem-vindos. Para mudanças que afetam dependências, por favor rode a suíte de testes antes de abrir PR.
