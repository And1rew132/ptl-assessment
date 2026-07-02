# Engineering Decisions

[Back to README](../README.md) | [Architecture](architecture.md) | [Backend](backend.md) | [Frontend](frontend.md) | [Testing](testing.md) | [Docker](docker.md)

This assessment is intentionally structured to show how the solution approaches a real-world feature, not just to collect framework usage. The code favors explicit boundaries, testable use cases, and deployment clarity over clever abstractions.

## Design Goals

- Keep business behavior independent from HTTP, persistence, background jobs, and UI details.
- Make frontend workflow state testable without coupling it to one large root component.
- Use framework features where they reduce operational work, but avoid hiding the core wallet behavior behind framework-specific patterns.
- Document tradeoffs so the follow-up discussion can focus on decisions rather than reconstruction.

## Backend Choices

The backend uses a layered .NET structure:

- `Domain` owns wallet, money, currency, and exchange-rate rules.
- `Application` owns use cases and abstractions for repositories and exchange-rate providers.
- `Infrastructure` owns EF Core persistence.
- `Ecb` owns upstream XML parsing and provider mapping.
- `Api` owns HTTP endpoints, dependency composition, error mapping, and Hangfire configuration.

This keeps the wallet and exchange-rate behavior testable without a running API or database. It also keeps the ECB feed integration replaceable, which matters because external XML formats and upstream outages should not leak through the application boundary.

## Frontend Choices

The frontend uses Vue components, composables, and utilities together:

- Components render reusable UI surfaces such as panels, tables, toolbar actions, and dialogs.
- `useWalletDashboard` owns page workflow state and API orchestration.
- `utils/api.ts` owns typed HTTP calls and RFC 9457 `ProblemDetails` parsing.
- `utils/transactions.ts` owns transaction labeling, signed amount calculation, and date formatting.
- Pure helpers such as formatting and wallet option lists stay in `utils`.

Pinia was not added because the app currently has one dashboard-level workflow and no cross-page state. A composable gives the same testability with less global state. If the app grows into multiple pages sharing wallet/session state, Pinia would become the natural next step.

Vue Router was also not added for the first wallet detail page. The current browser-history helper supports direct `/wallets/{id}` links and back navigation without making routing a new dependency. If more pages are added, Vue Router becomes the better abstraction.

## Error Handling

The API maps expected domain and application failures to RFC 9457 `ProblemDetails` responses. The frontend parses those responses into `ApiError` and presents consistent fallback messages through `getApiErrorMessage`.

This avoids stringly-typed error handling between frontend and backend and gives clients a stable error contract.

## Testing Strategy

Backend tests live under `backend/tests` so backend source and backend verification stay together. Frontend tests live beside the Vue, composable, and utility code they exercise.

Coverage reports are generated for both stacks:

- Backend: `backend/coverage/index.html`
- Frontend: `frontend/coverage/index.html`

The tests focus on behavior that is expensive to verify manually: wallet rules, transaction recording, balance modification, exchange-rate import behavior, ECB parsing, API problem mapping, frontend API parsing, composable workflow state, and component event contracts.

## Deployment Choices

Deployment assets are grouped under `deploy/`:

- `deploy/docker`: local/container build assets.
- `deploy/chart`: Kubernetes Helm chart values and templates.

The chart keeps environment-specific values, such as hostnames and image tags, out of application code. Public Basic Auth is handled at Traefik, not in the API, because it is deployment protection for the assessment environment rather than product authentication.

## Tradeoffs

- Minimal APIs keep the HTTP layer small for this scope. Controllers would be reasonable if endpoint count or policy complexity grew.
- The frontend uses a composable instead of Pinia because global state would currently add ceremony without solving a real sharing problem.
- The API can apply migrations on startup, but this is disabled by default and controlled by configuration. In a stricter production environment, migrations would be a separate deployment step.
- The deployed database is chart-managed for assessment simplicity. A managed database or external PostgreSQL service would be preferable for a longer-lived production service.
