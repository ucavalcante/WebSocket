# Frontend (Angular 20 - Standalone)

Estrutura do frontend para o projeto de estudo.

Pastas sugeridas:
- src/app/components
- src/app/services
- src/app/pages
- src/assets
- e2e/

Comandos para criar o projeto (exemplo):

```bash
npx -p @angular/cli ng new front --standalone --routing=false --style=scss
cd front
npm install @microsoft/signalr
```

Sugerimos criar um `SignalrService` para centralizar a conexão e componentes standalone para UI.