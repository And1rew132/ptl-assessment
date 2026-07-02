# PTL Wallet Assessment

Full-stack wallet assessment for the Senior Software Engineer interview.

## Stack

- Backend: .NET 10, minimal APIs, EF Core, PostgreSQL, Hangfire.
- Frontend: Vue 3, TypeScript, Vite, PrimeVue.
- Tests: xUnit for backend, Vitest and Vue Test Utils for frontend.
- Workspace: npm workspaces and Turborepo.

## Project Layout

- `backend/`: .NET API, application, domain, infrastructure, and ECB integration projects.
- `frontend/`: Vue application.
- `backend/tests/`: backend xUnit test project.
- `deploy/chart/`: Helm chart synced by CR Argo CD.
- `deploy/docker/`: backend/frontend Dockerfiles and Compose deployment file.
- `docs/`: architecture, engineering decisions, backend, frontend, testing, and deployment notes.

## Quick Start

```bash
export PATH="$HOME/.dotnet:$PATH"
npm install
docker compose -f deploy/docker/docker-compose.yml up -d postgres
cd backend
dotnet tool restore
dotnet dotnet-ef database update --project PtlWallet.Infrastructure --startup-project PtlWallet.Api
dotnet run --project PtlWallet.Api
```

In another terminal:

```bash
npm --workspace @ptl-wallet/frontend run dev
```

The API listens on `http://localhost:5062`. The frontend dev server runs on the Vite-selected local port, usually `http://localhost:5173`.

## Verification

```bash
npm test
npm run coverage
npm run build
```

## Documentation

- [Architecture](docs/architecture.md)
- [Engineering Decisions](docs/decisions.md)
- [Backend Development](docs/backend.md)
- [Frontend Development](docs/frontend.md)
- [Testing](docs/testing.md)
- [Docker Deployment](docs/docker.md)
