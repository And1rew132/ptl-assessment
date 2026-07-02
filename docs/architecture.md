# Architecture

[Back to README](../README.md) | [Decisions](decisions.md) | [Backend](backend.md) | [Frontend](frontend.md) | [Testing](testing.md) | [Docker](docker.md)

The application is split into backend, frontend, tests, and local infrastructure.

## System View

```mermaid
flowchart LR
    Browser[Browser] --> Frontend[Vue frontend]
    Frontend --> ApiClient[frontend/src/utils/api.ts]
    ApiClient --> Api[Minimal API]
    Api --> App[Application services]
    App --> Domain[Domain model]
    App --> Repos[Repository abstractions]
    Repos --> Ef[EF Core infrastructure]
    Ef --> Postgres[(PostgreSQL)]
    App --> Provider[Exchange-rate provider abstraction]
    Provider --> Ecb[ECB adapter]
    Ecb --> EcbFeed[ECB daily XML feed]
    Api --> Hangfire[Hangfire jobs]
    Hangfire --> App
```

## Backend Projects

- `backend/PtlWallet.Api`: minimal API host, HTTP endpoints, dependency registration, error mapping, Hangfire configuration, and startup behavior.
- `backend/PtlWallet.Application`: wallet and exchange-rate use cases, DTOs, repository abstractions, balance modification strategies, and provider abstractions.
- `backend/PtlWallet.Domain`: wallet, money, currency, exchange-rate snapshot, and domain exceptions.
- `backend/PtlWallet.Infrastructure`: EF Core PostgreSQL context, repositories, and migrations.
- `backend/PtlWallet.Ecb`: ECB XML client and exchange-rate provider implementation.
- `backend/PtlWalletAssessment.slnx`: backend solution containing all .NET projects and backend tests.

The API depends inward on application abstractions and composes infrastructure/ECB adapters at startup. Domain code does not depend on persistence, HTTP, Hangfire, or ECB transport details.

```mermaid
flowchart TD
    ApiProject[PtlWallet.Api] --> ApplicationProject[PtlWallet.Application]
    ApiProject --> InfrastructureProject[PtlWallet.Infrastructure]
    ApiProject --> EcbProject[PtlWallet.Ecb]
    InfrastructureProject --> ApplicationProject
    InfrastructureProject --> DomainProject[PtlWallet.Domain]
    EcbProject --> ApplicationProject
    ApplicationProject --> DomainProject
```

## Frontend Structure

- `frontend/src/utils/api.ts`: typed API client and `ProblemDetails` parsing.
- `frontend/src/utils/transactions.ts`: transaction presentation helpers.
- `frontend/src/components`: reusable Vue presentation components.
- `frontend/src/composables`: page workflow state and API orchestration.
- `frontend/src/utils`: pure helpers and shared UI options/types.

`App.vue` should remain a thin composition root. Keep reusable UI and workflow logic out of the root component unless it is genuinely page-only.

```mermaid
flowchart TD
    AppVue[App.vue] --> Components[components]
    AppVue --> DashboardComposable[composables/useWalletDashboard]
    DashboardComposable --> ApiClient[utils/api.ts]
    Components --> Utils[utils]
    Components --> TransactionUtils[utils/transactions.ts]
    ApiClient --> BackendApi[Backend API]
```

## Deployment Assets

- `deploy/docker/Dockerfile.backend`: backend API container build.
- `deploy/docker/Dockerfile.frontend`: frontend static container build.
- `deploy/docker/docker-compose.yml`: local Postgres plus optional full-stack `app` profile.
- `.github/workflows/container.yml`: GHCR image publishing and deployment image pinning.
- `deploy/chart`: Helm chart for API, frontend, Postgres, Traefik routing, and Traefik Basic Auth.

```mermaid
flowchart LR
    Push[Push to main] --> Actions[GitHub Actions]
    Actions --> ApiImage[GHCR API image]
    Actions --> FrontendImage[GHCR frontend image]
    Actions --> Pin[Pin deploy manifests to SHA]
    Pin --> Argo[CR Argo CD]
    Argo --> K8s[ptl-assessment namespace]
```

## Runtime Flow

1. The frontend calls the API through `frontend/src/utils/api.ts`.
2. API endpoints delegate wallet and exchange-rate work to application services.
3. Application services use repository/provider abstractions.
4. Infrastructure persists wallets, wallet transactions, and exchange rates in PostgreSQL.
5. The ECB adapter imports daily rates from the ECB XML feed and maps upstream failures to application-level provider errors. See [ECB Feed Format](backend.md#ecb-feed-format) for the `GESMES`, `EuroFxRef`, and `Cube` terminology used by that parser.
6. Public deployment traffic is protected at Traefik with Basic Auth middleware, leaving the application free of assessment-only authentication code.

## Error Handling

Backend domain/application failures are mapped to RFC 9457 `ProblemDetails` responses using the `application/problem+json` media type:

- Validation and malformed requests: `400`
- Missing wallets: `404`
- Insufficient funds or concurrency conflicts: `409`
- Missing requested exchange rates: `422`
- Upstream exchange-rate provider failures or unavailable rates: `424`

Frontend code should route failures through `getApiErrorMessage(error, fallback)` so user-facing messages are consistent.
