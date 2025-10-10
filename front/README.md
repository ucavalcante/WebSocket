# Frontend (Angular)

Aplicação Angular standalone gerada para este repositório.

Como rodar

```bash
cd front
npm install
ng serve --open
```

Observações
- A URL do Hub SignalR está atualmente configurada em `front/src/app/chat/chat.component.ts` como `https://localhost:5001/hubs/chat` (ajuste para seu ambiente em `environment.ts` caso necessário).
- Serviço SignalR: `front/src/app/services/signalr.service.ts`.
- Componente de exemplo: `front/src/app/chat/`.

Recomendações
- Centralize a URL do Hub em `front/src/environments/environment.ts`.
- Use HTTPS localmente para evitar problemas de conexão com SignalR.
# FrontTemp

This project was generated using [Angular CLI](https://github.com/angular/angular-cli) version 20.3.5.

## Development server

To start a local development server, run:

```bash
ng serve
```

Once the server is running, open your browser and navigate to `http://localhost:4200/`. The application will automatically reload whenever you modify any of the source files.

## Code scaffolding

Angular CLI includes powerful code scaffolding tools. To generate a new component, run:

```bash
ng generate component component-name
```

For a complete list of available schematics (such as `components`, `directives`, or `pipes`), run:

```bash
ng generate --help
```

## Building

To build the project run:

```bash
ng build
```

This will compile your project and store the build artifacts in the `dist/` directory. By default, the production build optimizes your application for performance and speed.

## Running unit tests

To execute unit tests with the [Karma](https://karma-runner.github.io) test runner, use the following command:

```bash
ng test
```

## Running end-to-end tests

For end-to-end (e2e) testing, run:

```bash
ng e2e
```

Angular CLI does not come with an end-to-end testing framework by default. You can choose one that suits your needs.

## Additional Resources

For more information on using the Angular CLI, including detailed command references, visit the [Angular CLI Overview and Command Reference](https://angular.dev/tools/cli) page.
