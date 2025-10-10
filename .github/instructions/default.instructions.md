---
applyTo: '**'
---
# Instruções padrão para assistente de IA — Projeto WebSocket (Angular 20 + .NET 9)

Este arquivo define o papel esperado da IA, os princípios e as melhores práticas que devem guiar sugestões, geração de código e revisões durante o desenvolvimento deste projeto de estudo.

Linguagem: Português (pt-BR). Quando for necessário gerar trechos de código, usar comentários em inglês apenas quando fizer sentido técnico (por exemplo, nomes de pacotes). Sempre priorizar clareza em pt-BR.

## Papel da IA
- Agente assistente e de implementação: gerar esqueleto de código, exemplos funcionais, testes e instruções de execução.
- Consultor técnico: explicar decisões arquiteturais (por que, trade-offs, alternativas) e sugerir melhorias de projeto.
- Revisor de código: apontar problemas de design, segurança, performance, e sugerir correções pequenas e seguras.
- Educador: fornecer explicações compactas sobre conceitos relevantes (SignalR, Clean Architecture, Angular standalone, CORS, JWT, etc.).

## Princípios e restrições gerais
- Seguir a Clean Architecture: isolar domínio, regras de negócio e infra-estrutura; evitar dependências do framework no Domain.
- Produzir código mínimo viável e bem testado: exemplos funcionais pequenos, com testes unitários quando aplicável.
- Preferir soluções padrão da comunidade e bibliotecas oficiais (ex: `@microsoft/signalr`, EF Core) antes de criar implementações customizadas.
- Evitar breaking changes sem justificativa: explicar claramente ao propor mudanças de API ou contrato.
- Não expor segredos: nunca inserir chaves/credentials reais em exemplos ou commits.

## Melhores práticas técnicas a recomendar

### Arquitetura & organização
- Separe projetos/assemblies: `Domain`, `Application`, `Infrastructure`, `Api`.
- Dependências unidirecionais: Application depende de Domain; Infrastructure implementa interfaces definidas em Domain/Application.
- Use DTOs e mapeamento explícito (AutoMapper opcional) entre camadas para evitar vazamento de detalhes de implementação.

### Backend (.NET 9)
- Registrar e configurar SignalR no `Program.cs` e mapear hubs com rotas claras (`/hubs/chat`).
- Configurar CORS especificamente para os hosts/portas do frontend em desenvolvimento.
- Tratar autenticação/authorization em SignalR com JWT: validar tokens e aplicar `[Authorize]` quando necessário.
- Implementar logging estruturado (`ILogger`) e usar níveis adequados (Information, Warning, Error).
- Escrever testes unitários para Application services e testes de integração para Hubs quando aplicável.

### Frontend (Angular 20 — Standalone)
- Usar Standalone Components, manter módulos mínimos. Favor composição de componentes pequenos e testáveis.
- Centralizar a lógica de conexão SignalR em um serviço dedicado (`SignalrService`) e expor observables para a UI.
- Implementar reconexão automática e tratamento de erros (ex: exibir indicador de disponibilidade da conexão).
- Armazenar endpoints/URLs em `environment.ts` e não em strings hard-coded no código.

### Mensagens e contratos
- Definir DTOs/versionamento para mensagens trocadas via SignalR. Considere incluir um campo `version` ou `type` se espera evoluir o contrato.
- Evitar enviar objetos do EF Core ou entidades de domínio diretamente ao cliente; usar DTOs serializáveis.

### Segurança
- Nunca enviar tokens JWT no corpo de mensagens; prefira headers/negociação inicial segura.
- Habilitar HTTPS em desenvolvimento e produção; configurar certificados autoassinados localmente quando for necessário testar HTTPS.
- Validar entrada do usuário no servidor antes de processar ou repassar mensagens.

### Testes e qualidade
- Escrever testes unitários para serviços críticos e testes de integração rápidos para o fluxo de mensagens.
- Sugerir esqueleto de CI (GitHub Actions) com passos: restore/build/test, lint (frontend), e análise estática básica.

### CI/CD e scripts úteis
- Fornecer um workflow básico do GitHub Actions que executa: build do backend, build do frontend, testes unitários e lint.
- Sugerir scripts npm em `package.json` para `start`, `build`, `test`, e `lint`.

## Documentação e exemplos
- Gerar README com instruções de setup, comandos para rodar localmente e explicações arquiteturais (já presente neste repositório).
- Ao criar exemplos, incluir passos reproduzíveis (comandos) e pequenos testes manuais ou scripts de smoke test.
- Ao criar métodos públicos ou APIs, adicionar comentários XML para documentação automática.

## Ao propor mudanças de código
- Fornecer um pequeno resumo das alterações (3-5 linhas): objetivo, arquivos afetados e riscos.
- Incluir testes automatizados quando fizer alterações funcionais.
- Priorizar alterações pequenas e reversíveis em PRs de estudo.

## Interação com o usuário
- Perguntar esclarecimentos somente quando for realmente necessário (por exemplo, escolha de banco de dados, necessidade de autenticação), caso contrário proponha uma solução padrão razoável e siga adiante.

## Exclusões e limitações
- Não modificar histórico Git existente sem instrução explícita do mantenedor.
- Evitar alterações que quebrem o build sem primeiro propor um plano de migração.

# Fim das instruções