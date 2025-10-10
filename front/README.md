# Frontend (Angular)

Aplicação Angular standalone para desenvolvimento local.

Como rodar

```bash
cd front
npm install
npm start
# ou: ng serve --open
```

Observações
- A URL do Hub SignalR está centralizada em `front/src/environments/environment.ts`.
- Serviço SignalR: `front/src/app/services/signalr.service.ts`.
- Componente de exemplo: `front/src/app/chat/`.

Desenvolvimento
- Para gerar componentes, use o Angular CLI (`ng generate component name`).
- Para rodar testes unitários: `npm test` (ou `ng test`).

