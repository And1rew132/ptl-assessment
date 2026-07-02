# Frontend Development

[Back to README](../README.md) | [Architecture](architecture.md) | [Decisions](decisions.md) | [Backend](backend.md) | [Testing](testing.md) | [Docker](docker.md)

Run workspace commands from the project root.

## Common Commands

```bash
npm install
npm --workspace @ptl-wallet/frontend test
npm --workspace @ptl-wallet/frontend run build
npm --workspace @ptl-wallet/frontend run dev
```

The dev server expects the API at `http://localhost:5062`. Override with `VITE_API_BASE_URL` when needed:

```bash
VITE_API_BASE_URL=http://localhost:5062 npm run dev
```

Keep `VITE_API_BASE_URL` origin-only, without a trailing slash or `/api` suffix. The API client owns endpoint paths.

## Developer Tooling

This is a plain Vue/Vite app, so it uses `vite-plugin-vue-devtools` rather than Nuxt DevTools. Nuxt DevTools is intended for Nuxt applications and would add the wrong framework assumptions here.

## Source Layout

- `src/utils/api.ts`: fetch wrapper, endpoint helpers, API DTOs, and error parsing.
- `src/utils/transactions.ts`: transaction labels, signed wallet amounts, and date formatting.
- `src/components`: reusable Vue components.
- `src/composables`: stateful workflow composition.
- `src/utils`: pure helpers, shared options, and small types.

`App.vue` should stay as a page composition shell. Put table markup, dialogs, and reusable panel/header controls in components. Put API orchestration and related state in composables.

Wallet detail pages use lightweight browser history handling for `/wallets/{walletId}` rather than adding Vue Router for a single route. If the application grows beyond dashboard and detail pages, Vue Router should replace this local route handling.

```mermaid
flowchart TD
    App[App.vue] --> Toolbar[AppToolbar]
    App --> Panels[AppPanel]
    Panels --> WalletTable[WalletTable]
    Panels --> RatesTable[ExchangeRatesTable]
    App --> CreateDialog[CreateWalletDialog]
    App --> ModifyDialog[ModifyBalanceDialog]
    App --> Detail[WalletDetailPage]
    App --> Dashboard[useWalletDashboard]
    Dashboard --> Api[utils/api.ts]
    WalletTable --> Format[utils/format.ts]
    Detail --> Transactions[WalletTransactionsTable]
    Transactions --> TransactionUtils[utils/transactions.ts]
    CreateDialog --> Options[utils/walletOptions.ts]
    ModifyDialog --> Options
```

## API Errors

`src/utils/api.ts` parses RFC 9457 `ProblemDetails` and throws `ApiError`. Components and composables should use `getApiErrorMessage(error, fallback)` rather than formatting raw response bodies.

```mermaid
sequenceDiagram
    participant Component as Component
    participant Composable as useWalletDashboard
    participant Api as utils/api.ts
    participant Server as Backend API

    Component->>Composable: submit action
    Composable->>Api: call endpoint helper
    Api->>Server: fetch request
    Server-->>Api: JSON or ProblemDetails
    Api-->>Composable: data or ApiError
    Composable-->>Component: reactive state and message
```

## Dependency Practice

Dependencies are pinned in workspace `package.json` files and resolved in the root `package-lock.json`. Use root-level `npm install` when changing packages and keep the manifest and lockfile in sync.

The production build currently reports a Vite chunk-size warning caused by the PrimeVue bundle. That warning is acceptable for this assessment unless the UI grows enough to justify route-level or dynamic code splitting.
