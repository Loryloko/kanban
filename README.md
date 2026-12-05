# Kanban

![CI](https://github.com/Loryloko/kanban/actions/workflows/ci.yml/badge.svg)

Applicazione web per gestire attività in stile Kanban (come Trello): board, colonne e card che si spostano con il drag and drop, con aggiornamenti in tempo reale tra schede aperte.

## Funzionalità

- Registrazione e login con JWT
- Board, colonne e card private di ogni utente
- Drag and drop delle card, anche tra colonne, con aggiornamento ottimistico
- Aggiornamenti in tempo reale con SignalR: aprendo la stessa board in più schede, le modifiche compaiono subito ovunque
- Test automatici e integrazione continua con GitHub Actions

## Tecnologie

**Backend:** C#, ASP.NET Core (.NET 11), Entity Framework Core, SQLite, autenticazione JWT, SignalR
**Frontend:** React 19, TypeScript, Vite, React Router, TanStack Query, axios
**Test e CI:** xUnit, Vitest, GitHub Actions

## Architettura

```
src/
  Kanban.Domain          entità (User, Board, Column, Card)
  Kanban.Infrastructure  DbContext, migrazioni, accesso ai dati
  Kanban.Api             controller, DTO, autenticazione JWT, hub SignalR
tests/
  Kanban.Api.Tests       test xUnit con database SQLite in memoria
frontend/                app React
```

Scelte di progetto:

- **Permessi per utente:** ogni risorsa è filtrata per proprietario; se non è tua, l'API risponde 404.
- **Spostamento card:** il server rinumera le posizioni in modo coerente; il frontend replica la stessa logica per aggiornare lo schermo subito (aggiornamento ottimistico con rollback in caso di errore).
- **Tempo reale:** il server avvisa con un evento, il client ricarica i dati con l'API già esistente, così c'è una sola fonte di verità.

## Come avviarlo

Servono .NET 11 SDK e Node.js 22.

```bash
# Backend
dotnet tool install --global dotnet-ef
dotnet ef database update -p src/Kanban.Infrastructure -s src/Kanban.Api
dotnet run --project src/Kanban.Api

# Frontend (in un altro terminale)
cd frontend
npm install
npm run dev
```

L'API ascolta su http://localhost:5299, il frontend su http://localhost:5173.
In produzione la chiave JWT va impostata con la variabile d'ambiente `Jwt__Key` (almeno 32 caratteri).

## Test

```bash
dotnet test
cd frontend && npm test
```

## Sviluppi futuri

- Board condivise tra più utenti
- Docker e PostgreSQL
- Deploy online