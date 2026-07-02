# Testing

[Back to README](../README.md) | [Architecture](architecture.md) | [Decisions](decisions.md) | [Backend](backend.md) | [Frontend](frontend.md) | [Docker](docker.md)

The project has backend and frontend test suites. Run both before handoff through Turborepo.

## All Tests

Run from the project root:

```bash
npm install
npm test
```

`npm test` runs `turbo run test`, which builds and tests both workspaces.

```mermaid
flowchart LR
    Root[npm test] --> Turbo[turbo run test]
    Turbo --> BackendBuild["@ptl-wallet/backend build"]
    Turbo --> FrontendBuild["@ptl-wallet/frontend build"]
    BackendBuild --> BackendTests["xUnit backend tests"]
    FrontendBuild --> FrontendTests["Vitest frontend tests"]
```

## Coverage Reports

Run coverage from the project root:

```bash
npm run coverage
```

This produces human-readable reports for both stacks:

- Backend C# coverage: `backend/coverage/index.html`
- Frontend TypeScript/Vue coverage: `frontend/coverage/index.html`

The backend uses Coverlet's `XPlat Code Coverage` collector and ReportGenerator. The frontend uses Vitest with the V8 coverage provider, so `.ts` utilities, Vue components, and composables are reported together.

## Backend

Run directly from the project root:

```bash
export PATH="$HOME/.dotnet:$PATH"
dotnet test backend/PtlWalletAssessment.slnx
```

Backend tests live under `backend/tests/PtlWallet.Tests` and cover:

- Domain wallet behavior and money operations.
- Wallet transaction recording and transaction DTOs.
- Exchange-rate conversion behavior.
- Application exchange-rate import behavior.
- ECB client parsing and provider failure mapping.
- API `ProblemDetails` status mapping.

Backend coverage can also be run directly:

```bash
npm --workspace @ptl-wallet/backend run coverage
```

## Frontend

Run directly from the project root:

```bash
npm --workspace @ptl-wallet/frontend test
```

Frontend tests use Vitest, Vue Test Utils, and jsdom.

Test placement:

- Utility tests live beside utilities under `frontend/src/utils`.
- Composable tests live under `frontend/src/composables`.
- Component tests live beside the component under test.

Current coverage focuses on API client behavior, dashboard/detail workflow state, representative component events, transaction presentation helpers, and formatting helpers.

Frontend coverage can also be run directly:

```bash
npm --workspace @ptl-wallet/frontend run coverage
```

```mermaid
flowchart TD
    FrontendTests[Frontend tests] --> ApiTests[utils/api.test.ts]
    FrontendTests --> ComposableTests[composables/useWalletDashboard.test.ts]
    FrontendTests --> ComponentTests[components/AppToolbar.test.ts]
    FrontendTests --> UtilityTests[utils/format.test.ts]
```

## Full Verification

```bash
export PATH="$HOME/.dotnet:$PATH"
npm test
npm run build
```
