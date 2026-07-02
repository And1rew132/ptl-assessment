# Docker Deployment

[Back to README](../README.md) | [Architecture](architecture.md) | [Backend](backend.md) | [Frontend](frontend.md) | [Testing](testing.md)

[Back to README](../README.md) | [Architecture](architecture.md) | [Decisions](decisions.md) | [Backend](backend.md) | [Frontend](frontend.md) | [Testing](testing.md)

Docker assets live under `deploy/docker/`.

## Images

- `deploy/docker/Dockerfile.backend`: builds and publishes the .NET API, then runs it on the ASP.NET runtime image.
- `deploy/docker/Dockerfile.frontend`: builds the Vue/Vite frontend and serves static files with nginx.
- `deploy/docker/docker-compose.yml`: local Postgres plus optional full-stack app services.
- `deploy/docker/nginx.conf`: nginx SPA fallback and frontend health endpoint.
- `deploy/chart`: Helm chart consumed by CR Argo CD.
- `.github/workflows/container.yml`: builds and publishes GHCR images for deployment.

```mermaid
flowchart LR
    BackendDockerfile[Dockerfile.backend] --> DotnetSdk[dotnet/sdk build stage]
    DotnetSdk --> Publish[dotnet publish]
    Publish --> AspNetRuntime[dotnet/aspnet runtime image]

    FrontendDockerfile[Dockerfile.frontend] --> NodeBuild[node build stage]
    NodeBuild --> ViteBuild[Vite dist]
    ViteBuild --> Nginx[nginx runtime image]
```

## Local Full-Stack Containers

The `api` and `frontend` services are behind the `app` Compose profile so the existing Postgres-only workflow still works.

```mermaid
flowchart LR
    Browser[Browser] -->|http://localhost:8081| Frontend[frontend container]
    Frontend -->|static files| Browser
    Browser -->|http://localhost:5062/api| Api[api container]
    Api -->|5432 internal| Postgres[(postgres container)]
    Api --> Ecb[ECB feed]
```

Start the full stack:

```bash
docker compose -f deploy/docker/docker-compose.yml --profile app up -d --build
```

Endpoints:

- API: `http://localhost:5062`
- Frontend: `http://localhost:8081`
- Postgres: `localhost:5433`

Stop the full stack:

```bash
docker compose -f deploy/docker/docker-compose.yml --profile app down
```

## Configuration

The local Compose deployment sets:

- `ConnectionStrings__WalletDb` to use the Compose `postgres` service.
- `Database__ApplyMigrationsOnStartup=true` for local container convenience.
- `Jobs__RunWorkerInApi=true`, `Jobs__ExposeDashboard=true`, and `Jobs__RegisterRecurringJobs=true`.
- Frontend build arg `VITE_API_BASE_URL=http://localhost:5062`.

For shared environments, prefer explicit migration jobs and set database/job flags deliberately rather than copying the local defaults blindly.

## Kubernetes Deployment

Production-style deployment is GitOps-based:

```mermaid
flowchart LR
    Repo[and1rew132/ptl-assessment] --> Workflow[GitHub Actions]
    Workflow --> Ghcr[GHCR images]
    Workflow --> HelmValues[deploy/chart/values.yaml pinned image tags]
    Infra[cr/technology/infra-as-code] --> Argo[Argo CD Application]
    Argo --> K8s[ptl-assessment namespace]
    K8s --> Traefik[Traefik IngressRoute + BasicAuth middleware]
```

The CR infra repository registers this app with Argo CD from `argo-cd/apps/ptl-assessment.yaml`. The application repo owns the Helm chart under `deploy/chart`.

Deployment URL:

- `https://ptl-assesment.andrewazzopardi.dev`

Images:

- `ghcr.io/and1rew132/ptl-assessment-api`
- `ghcr.io/and1rew132/ptl-assessment-frontend`

For Kubernetes deployment, the frontend API origin is provided at runtime by the chart-managed `/config.js` ConfigMap:

The deployed host and related URLs are chart values in `deploy/chart/values.yaml`:

- `host`
- `frontend.apiBaseUrl`
- `api.corsAllowedOrigins`
- `images.api.tag`
- `images.frontend.tag`
- `basicAuth.secretName`

Local Compose can still pass `VITE_API_BASE_URL` as a build arg for convenience, but shared deployments should prefer the chart value so the same frontend image can be promoted without rebuilding for each host.

## Live Kubernetes Secrets

Do not commit deployment credentials. These secrets must exist in the `ptl-assessment` namespace:

- `ghcr-ptl-assessment`: image pull secret that can read the private GHCR packages.
- `ptl-assessment-db`: database settings with keys `database`, `username`, `password`, and `connection-string`.
- `ptl-assessment-basic-auth`: Traefik BasicAuth secret with a `users` key containing htpasswd-formatted credentials.

Example secret shape:

```bash
kubectl -n ptl-assessment create secret generic ptl-assessment-db \
  --from-literal=database=ptl_wallet \
  --from-literal=username=ptl \
  --from-literal=password='<password>' \
  --from-literal=connection-string='Host=ptl-assessment-postgres;Port=5432;Database=ptl_wallet;Username=ptl;Password=<password>'

kubectl -n ptl-assessment create secret generic ptl-assessment-basic-auth \
  --from-literal=users='ptl:<htpasswd-hash>'
```

Cluster commands for CR should be run through `ssh cr-k3s "..."`.

## Build Images Directly

Backend:

```bash
docker build -f deploy/docker/Dockerfile.backend -t ptl-wallet-api .
```

Frontend:

```bash
docker build -f deploy/docker/Dockerfile.frontend -t ptl-wallet-frontend --build-arg VITE_API_BASE_URL=http://localhost:5062 .
```
