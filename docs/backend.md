# Backend Development

[Back to README](../README.md) | [Architecture](architecture.md) | [Decisions](decisions.md) | [Frontend](frontend.md) | [Testing](testing.md) | [Docker](docker.md)

Run commands from the project root.

## Common Commands

```bash
export PATH="$HOME/.dotnet:$PATH"
dotnet restore backend/PtlWalletAssessment.slnx
dotnet build backend/PtlWalletAssessment.slnx
dotnet test backend/PtlWalletAssessment.slnx
```

Start PostgreSQL:

```bash
docker compose -f deploy/docker/docker-compose.yml up -d postgres
```

Run the API:

```bash
export PATH="$HOME/.dotnet:$PATH"
dotnet run --project backend/PtlWallet.Api
```

The API listens on `http://localhost:5062`.

## Migrations

`dotnet-ef` is installed through the backend local tool manifest.

```bash
export PATH="$HOME/.dotnet:$PATH"
cd backend
dotnet tool restore
```

Apply migrations:

```bash
dotnet dotnet-ef database update --project PtlWallet.Infrastructure --startup-project PtlWallet.Api
```

Create a migration:

```bash
dotnet dotnet-ef migrations add Name --project PtlWallet.Infrastructure --startup-project PtlWallet.Api --output-dir Persistence/Migrations
```

Migrations should be an explicit deploy step outside local development. The API only applies migrations on startup when `Database:ApplyMigrationsOnStartup=true`.

```mermaid
sequenceDiagram
    participant Dev as Developer
    participant Tool as dotnet-ef
    participant Infra as PtlWallet.Infrastructure
    participant Db as PostgreSQL

    Dev->>Tool: dotnet tool restore
    Dev->>Tool: database update
    Tool->>Infra: load WalletDbContext
    Infra->>Db: apply pending migrations
```

## Hangfire Configuration

Hangfire storage is registered, but runtime behavior is configuration-gated:

- `Jobs:RunWorkerInApi`: starts a worker inside the API process.
- `Jobs:ExposeDashboard`: exposes `/jobs`.
- `Jobs:RegisterRecurringJobs`: registers the ECB import recurring job on startup.
- `Jobs:ExchangeRateImportCron`: schedule used when recurring jobs are registered.

Base `appsettings.json` disables worker, dashboard, recurring registration, and startup migrations. `appsettings.Development.json` enables them for local convenience.

```mermaid
flowchart LR
    Config[Jobs configuration] --> Worker{RunWorkerInApi}
    Config --> Dashboard{ExposeDashboard}
    Config --> Recurring{RegisterRecurringJobs}
    Worker -->|true| HangfireWorker[In-process worker]
    Dashboard -->|true| JobsDashboard[/jobs dashboard]
    Recurring -->|true| EcbJob[Recurring ECB import]
    EcbJob --> ImportService[ExchangeRateImportService]
```

## ECB Feed Format

The exchange-rate import reads the European Central Bank daily euro foreign exchange reference feed configured by `Ecb:DailyRatesUrl`. The XML namespace strings in `PtlWallet.Ecb` are identifiers from the feed, not URLs the application calls.

- `ECB`: European Central Bank, the upstream publisher for the EUR reference rates.
- `GESMES`: the XML/message vocabulary used for the feed envelope and metadata.
- `EuroFxRef`: the ECB vocabulary used for the exchange-rate payload.
- `Cube`: the ECB element name for the nested rate data. The outer cube contains feed data, the date cube has a `time` attribute, and each currency cube has `currency` and `rate` attributes.

The namespace values look old, but they must match the XML exactly. ECB still emits `http://www.gesmes.org/xml/2002-08-01` and `http://www.ecb.int/vocabulary/2002-08-01/eurofxref`; changing them to newer-looking domains would break namespace-aware parsing.

```xml
<gesmes:Envelope
  xmlns:gesmes="http://www.gesmes.org/xml/2002-08-01"
  xmlns="http://www.ecb.int/vocabulary/2002-08-01/eurofxref">
  <Cube>
    <Cube time="2026-07-02">
      <Cube currency="USD" rate="1.1399" />
    </Cube>
  </Cube>
</gesmes:Envelope>
```

```mermaid
flowchart TD
    Envelope[gesmes:Envelope metadata wrapper] --> OuterCube[Cube feed container]
    OuterCube --> DateCube[Cube time=date]
    DateCube --> RateCube[Cube currency + rate]
    RateCube --> Import[ExchangeRateImportService]
```

## API Endpoints

- `GET /api/health`
- `GET /api/wallets`
- `POST /api/wallets`
- `GET /api/wallets/{walletId}?currency=USD`
- `GET /api/wallets/{walletId}/transactions`
- `POST /api/wallets/{walletId}/modifybalance?amount=10&currency=EUR&operation=AddFunds`
- `GET /api/exchange-rates`
- `POST /api/exchange-rates/import`
- `GET /jobs` when `Jobs:ExposeDashboard=true`

## Wallet Transactions

Wallet balance changes are persisted as `wallet_transactions` records. New wallets record an `InitialBalance` transaction, and balance modifications record the requested amount/currency plus the converted wallet-currency amount and resulting balance.

```mermaid
sequenceDiagram
    participant UI as Wallet detail page
    participant API as Backend API
    participant Service as WalletService
    participant Wallet as Wallet aggregate
    participant DB as PostgreSQL

    UI->>API: GET /api/wallets/{id}/transactions
    API->>Service: GetTransactionsAsync(id)
    Service->>DB: load wallet and transactions
    DB-->>Service: wallet aggregate
    Service-->>API: transaction DTOs
    API-->>UI: ordered transaction history
```
