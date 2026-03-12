# E-Commerce AKS Platform - Design Spec

## Purpose

Build a full enterprise e-commerce platform on Azure Kubernetes Service (AKS) for CSA interview preparation. The project demonstrates microservices architecture, polyglot persistence, event-driven communication, GitOps deployment, and Infrastructure as Code.

## Services

| Service | Responsibility | Database | AKS Scaling |
|---|---|---|---|
| **Web SPA** | Blazor WASM storefront (Nginx container) | None | Standard 2 replicas |
| **Catalog API** | Product browsing, search | Cosmos DB | HPA (CPU/memory) |
| **Cart API** | Shopping cart management | Azure Cache for Redis | HPA (CPU/memory) |
| **Order API** | Order placement, history | Azure SQL | KEDA (Service Bus queue depth) |
| **Payment API** | Payment processing (simulated) | Azure SQL | Standard 2 replicas |
| **Inventory API** | Stock tracking, reservations | Azure SQL | Standard 2 replicas |
| **Notification Worker** | Order confirmations (log-based) | None (stateless consumer) | KEDA (Service Bus) |

All services are .NET 8.

## Communication Flow

1. Blazor SPA calls APIs via NGINX Ingress (path-based routing)
2. Cart API calls Order API to place an order
3. Order API publishes `OrderPlaced` to Service Bus topic
4. Payment API subscribes, processes payment, publishes `PaymentCompleted`
5. Inventory API subscribes to `PaymentCompleted`, decrements stock
6. Notification Worker subscribes to `PaymentCompleted`, logs confirmation

## Azure Infrastructure

| Service | Purpose |
|---|---|
| AKS | Container orchestration (2 node pools: system + workload) |
| ACR | Container image registry |
| Azure SQL | Orders, payments, inventory data |
| Cosmos DB | Product catalog (NoSQL) |
| Azure Cache for Redis | Cart data + catalog caching |
| Azure Service Bus | Async messaging (topics + subscriptions) |
| Azure Key Vault | Secrets + connection strings |
| Azure Monitor + Log Analytics | Centralized logging, metrics, alerts |
| Azure Front Door | Global entry point, WAF, SSL termination |
| Container Insights | AKS-specific monitoring |
| Azure Managed Grafana | Operations dashboards |

## AKS Architecture

- **Node pools:** `system` (cluster infra) + `workload` (app services)
- **Namespaces:** `ecommerce-app` (services), `ingress` (NGINX controller), `monitoring` (observability)
- **Ingress:** NGINX Ingress Controller, path-based routing (`/` for SPA, `/api/catalog`, `/api/cart`, `/api/orders`, `/api/payments`, `/api/inventory`)
- **Pod Identity:** Workload Identity for all Azure service access (no connection strings in pods)
- **Network Policies:** deny-all default in `ecommerce-app`, explicit allow rules per service
- **Resource quotas and limits** per namespace
- **Liveness + readiness probes** on all services

## Scaling Strategy

- **Catalog API & Cart API:** HPA based on CPU/memory (read-heavy)
- **Order API & Notification Worker:** KEDA scaling on Service Bus queue message count
- **Payment API & Inventory API:** Fixed 2 replicas (low traffic, high reliability)
- **Web SPA:** Fixed 2 replicas (static files, minimal resource usage)

## Database Strategy

- **Azure SQL:** Single server, separate databases for Orders/Payments and Inventory
- **Cosmos DB:** Product catalog - flexible schema for product attributes, optimized for reads
- **Azure Cache for Redis:** Cart session data + catalog query caching with TTL

## DevOps Pipeline

### Infrastructure as Code (Bicep)
- All Azure resources in Bicep modules under `deploy/bicep/`
- Parameterized for environments (dev, staging, prod)
- GitHub Actions workflow: `infra-deploy.yml` triggers on changes to `deploy/bicep/`

### App CI/CD (GitHub Actions)
- Per-service workflows triggered on changes to that service's `src/` folder
- Steps: build → test → docker build → push to ACR → update Helm values (image tag)
- CI only updates Git repo; Flux handles deployment

### GitOps (Flux v2)
- Flux installed on AKS, watches `deploy/k8s/` folder
- Helm releases per service with environment-specific values
- Automatic rollback via Flux health checks

### Helm Chart Structure
```
deploy/
  helm/
    ecommerce-common/       # Shared chart (base templates)
    catalog-api/
    cart-api/
    order-api/
    payment-api/
    inventory-api/
    notification-worker/
    web-spa/
  k8s/
    flux-system/            # Flux bootstrap
    releases/               # HelmRelease manifests per env
    infrastructure/         # Ingress, namespaces, network policies
  bicep/
    main.bicep
    modules/
```

### Environment Promotion
`dev` → `staging` → `prod` via PR-based promotion in `deploy/k8s/releases/`

## Observability

- **Container Insights** on AKS (node/pod metrics, container logs)
- **Log Analytics workspace** as central sink
- **.NET OpenTelemetry SDK** in all services (distributed tracing)
- **Application Insights** via OpenTelemetry exporter
- **Azure Managed Grafana** dashboards
- **Alerts:** dead-letter queue depth > 0, pod restarts > 3, HTTP 5xx > 1%, node CPU > 80%

## Security

- **Workload Identity** on all pods (federated tokens, no secrets in k8s)
- **Key Vault CSI Secret Store driver** for any remaining secrets
- **Network Policies** - deny-all default, explicit allow per service
- **Azure Front Door + WAF** - DDoS protection, OWASP rule set, rate limiting
- **ACR private endpoint** - images pulled over private network
- **Managed identity for Flux** - no image pull secrets
- **AKS Azure RBAC integration** - namespace-scoped roles

## Project Configuration

- **Azure Subscription:** 3627c4fc-76c5-45c1-8b83-50f6cabeafa5
- **Region:** West Europe (`westeurope`)
- **Resource Prefix:** `eshop`
- **GitHub Account:** Scythe190
- **Repo Name:** ecommerce-aks
- **.NET Version:** 8.0
- **Container Runtime:** Docker
