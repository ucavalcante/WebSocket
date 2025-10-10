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
## Projeto de estudos: WebSocket / SignalR (Angular 20 + .NET 9)

Este repositório contém um projeto de estudo que integra um backend .NET 9 (SignalR) com um frontend Angular 20 (standalone components) seguindo princípios de Clean Architecture.

Resumo rápido
- Backend: solution em `back/` com projetos em `back/src/` (Api, Domain, Application, Infrastructure).
- Frontend: código em `front/` (app + assets). Há também uma pasta `front/e2e` para testes end-to-end.
- Testes .NET: em `back/tests/` (ex.: `Infrastructure.Tests`).

Status atual
- Implementação mínima do backend e frontend presente na árvore do repositório. O backend inclui um `ChatHub` na pasta `back/src/Api/Hubs` e repositórios em `back/src/Infrastructure`.
- Testes básicos de repositório estão em `back/tests/Infrastructure.Tests`.

Requisitos locais
- .NET 9 SDK
- Node.js (recomenda-se >=18)
- npm (ou pnpm/yarn)

Como rodar (mínimo necessário)

Backend
1. Abrir terminal na raiz do repo e executar:

```bash
cd back/src/Api
dotnet run
```

Observações:
- O projeto API usa SignalR; o hub principal está mapeado em `/hubs/chat` (veja `back/src/Api/Program.cs` e `back/src/Api/Hubs/ChatHub.cs`).
- Se preciso, ajuste a URL/porta no `launchSettings.json` ou via variável de ambiente.

Frontend
1. Entrar em `front/`, instalar dependências e iniciar o dev server:

```bash
cd front
npm install
ng serve --open
```

Notas:
- A URL do Hub do SignalR deve ser configurada no frontend (ex.: `environment.ts`). Procure por usos de `@microsoft/signalr` no diretório `front/src`.

Testes

Executar testes .NET (xUnit):

```bash
cd back/tests/Infrastructure.Tests
dotnet restore
dotnet test
```

O que foi removido / por que sintetizei
- Comandos de criação inicial (dotnet new / ng new) e explicações muito longas foram removidos do README porque o repositório já contém os projetos criados.
- Discussões longas sobre LiteDB vs SQLite e exemplos extensos de código foram resumidos — essas decisões e trechos são úteis como nota técnica, mas podem ficar num arquivo separado (ex: docs/DECISIONS.md) se quisermos preservá-los.

Recomendações rápidas (próximos passos)
- Verificar/ajustar as configurações de CORS em `back/src/Api/Program.cs` para permitir o frontend local (ex.: http://localhost:4200) com AllowCredentials quando necessário.
- Centralizar a URL do Hub em `front/src/environments/*`.
- Adicionar um pequeno README em `back/` e outro em `front/` com comandos específicos se quiser separar responsabilidades.
- Adicionar um workflow CI mínimo (GitHub Actions) para build/test do backend e lint/test do frontend.

Contato e contribuições
- Este é um repositório de estudo. Sinta-se à vontade para abrir issues ou PRs com melhorias e correções.

---

Se quiser que eu adicione um README separado em `back/` ou `front/`, um arquivo de decisões (DB/choices) ou um workflow de CI básico, diga qual item prefere que eu crie primeiro.