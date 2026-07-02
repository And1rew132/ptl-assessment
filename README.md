# PTL Wallet Assessment

Full-stack wallet assessment for the Senior Software Engineer interview.

The application supports wallet creation, balance modifications, exchange-rate imports, converted balance views, and per-wallet transaction history. The implementation is intentionally structured to make the reasoning, abstractions, tests, and deployment choices easy to discuss afterward.

## Live Deployment

- URL: [https://ptl-assesment.andrewazzopardi.dev](https://ptl-assesment.andrewazzopardi.dev)
- Access: protected with Traefik Basic Auth. Credentials are shared separately.
- Deployment: GitHub Actions builds GHCR images, pins the Helm values to immutable image tags, and Argo CD syncs the chart.

## What Is Included

- Wallet creation with native currency and initial balance.
- Add funds, deduct funds, and force-deduct operations.
- Transaction history for each wallet, including requested amount, wallet-currency amount, and balance after the operation.
- ECB daily exchange-rate import and converted balance lookups.
- RFC 9457 `ProblemDetails` error responses from the API.
- Backend and frontend test suites with HTML coverage reports.
- Docker Compose, production container builds, and a Kubernetes Helm chart.

## Stack

- Backend: .NET 10, minimal APIs, EF Core, PostgreSQL, Hangfire.
- Frontend: Vue 3, TypeScript, Vite, PrimeVue.
- Tests: xUnit for backend, Vitest and Vue Test Utils for frontend.
- Workspace: npm workspaces and Turborepo.

## Architecture Summary

The backend is split by responsibility:

- `Domain`: core wallet, money, currency, exchange-rate, and transaction rules.
- `Application`: use cases, DTOs, repository abstractions, exchange-rate abstractions, and balance-modification strategies.
- `Infrastructure`: EF Core PostgreSQL persistence and migrations.
- `Ecb`: European Central Bank XML feed adapter.
- `Api`: minimal API endpoints, dependency composition, error mapping, and Hangfire setup.

The frontend keeps `App.vue` as a composition shell. Reusable UI lives in `frontend/src/components`, workflow state lives in `frontend/src/composables`, and API/formatting/transaction helpers live in `frontend/src/utils`.

## Project Layout

- `backend/`: .NET API, application, domain, infrastructure, and ECB integration projects.
- `frontend/`: Vue application.
- `backend/tests/`: backend xUnit test project.
- `deploy/chart/`: Helm chart synced by CR Argo CD.
- `deploy/docker/`: backend/frontend Dockerfiles and Compose deployment file.
- `docs/`: architecture, engineering decisions, backend, frontend, testing, and deployment notes.

## Quick Start

Prerequisites:

- .NET 10 SDK.
- Node.js and npm.
- Docker for local PostgreSQL or full-stack Compose.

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

For a local full-stack container run:

```bash
docker compose -f deploy/docker/docker-compose.yml --profile app up -d --build
```

- API: `http://localhost:5062`
- Frontend: `http://localhost:8081`
- Postgres: `localhost:5433`

## Verification

```bash
npm test
npm run coverage
npm run build
```

Coverage reports are generated at:

- Backend: `backend/coverage/index.html`
- Frontend: `frontend/coverage/index.html`

Current test focus:

- Wallet domain rules and transaction recording.
- Balance modification strategies and exchange-rate conversion.
- ECB XML parsing and import behavior.
- API `ProblemDetails` mapping.
- Frontend API parsing, composable workflow state, transaction presentation helpers, and component event contracts.

## Development Choices

- The API uses minimal APIs because the endpoint surface is small and explicit.
- Domain behavior is kept independent from EF Core, HTTP, Hangfire, and Vue.
- The frontend uses a composable instead of Pinia because the current app has one dashboard workflow and no broad shared state.
- The wallet detail page uses lightweight browser history handling instead of Vue Router. Vue Router would become the better choice once the app grows beyond this small page set.
- Basic Auth is handled by Traefik in deployment, not by the API, because it protects the assessment environment rather than representing product authentication.
- Database migrations are explicit for local development; startup migrations are configuration-gated for container/deployment convenience.

## Documentation

- [Architecture](docs/architecture.md)
- [Engineering Decisions](docs/decisions.md)
- [Backend Development](docs/backend.md)
- [Frontend Development](docs/frontend.md)
- [Testing](docs/testing.md)
- [Docker Deployment](docs/docker.md)
