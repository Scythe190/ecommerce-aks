# E-Commerce AKS Platform - Implementation Plan

> **For agentic workers:** REQUIRED: Use superpowers:subagent-driven-development (if subagents available) or superpowers:executing-plans to implement this plan. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build a full enterprise e-commerce platform on AKS with 7 .NET 8 microservices, polyglot persistence, Service Bus messaging, Bicep IaC, Helm charts, Flux GitOps, and GitHub Actions CI/CD.

**Architecture:** Microservices communicating via REST (sync) and Azure Service Bus topics (async). Blazor WASM SPA served via Nginx. NGINX Ingress Controller for path-based routing. Workload Identity for secret-free Azure access.

**Tech Stack:** .NET 8, Blazor WASM, EF Core, Azure SQL, Cosmos DB, Redis, Azure Service Bus, Docker, Helm, Flux v2, Bicep, GitHub Actions, OpenTelemetry

---

## Chunk 1: Project Scaffolding & Shared Libraries

### Task 1.1: Initialize Solution Structure

**Files:**
- Create: `ecommerce-aks.slnx`
- Create: `.gitignore`
- Create: `.editorconfig`
- Create: `Directory.Build.props`
- Create: `NuGet.Config`

- [ ] **Step 1: Create .NET solution file**
Run: `dotnet new slnx -n ecommerce-aks`

- [ ] **Step 2: Create Directory.Build.props for shared build settings**
```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

- [ ] **Step 3: Create .gitignore and .editorconfig**
Standard .NET gitignore + editorconfig with consistent formatting rules.

- [ ] **Step 4: Initialize git repo and commit**
```bash
git init
git add -A
git commit -m "chore: initialize solution structure"
```

### Task 1.2: Shared Contracts Library

**Files:**
- Create: `src/EShop.Contracts/EShop.Contracts.csproj`
- Create: `src/EShop.Contracts/Events/OrderPlaced.cs`
- Create: `src/EShop.Contracts/Events/PaymentCompleted.cs`
- Create: `src/EShop.Contracts/DTOs/ProductDto.cs`
- Create: `src/EShop.Contracts/DTOs/CartDto.cs`
- Create: `src/EShop.Contracts/DTOs/OrderDto.cs`

- [ ] **Step 1: Create class library project**
Run: `dotnet new classlib -n EShop.Contracts -o src/EShop.Contracts`

- [ ] **Step 2: Define Service Bus event contracts**
```csharp
// Events/OrderPlaced.cs
public record OrderPlaced(Guid OrderId, string CustomerEmail, decimal TotalAmount, DateTime PlacedAt);

// Events/PaymentCompleted.cs
public record PaymentCompleted(Guid OrderId, Guid PaymentId, decimal Amount, DateTime CompletedAt);
```

- [ ] **Step 3: Define shared DTOs**
Product, Cart, CartItem, Order, OrderItem DTOs used across services.

- [ ] **Step 4: Add to solution and commit**
```bash
dotnet sln add src/EShop.Contracts
git add -A && git commit -m "feat: add shared contracts library"
```

### Task 1.3: Shared ServiceDefaults Library (OpenTelemetry + Health Checks)

**Files:**
- Create: `src/EShop.ServiceDefaults/EShop.ServiceDefaults.csproj`
- Create: `src/EShop.ServiceDefaults/Extensions.cs`

- [ ] **Step 1: Create class library**
Run: `dotnet new classlib -n EShop.ServiceDefaults -o src/EShop.ServiceDefaults`

- [ ] **Step 2: Add OpenTelemetry + health check packages**
```
OpenTelemetry.Extensions.Hosting
OpenTelemetry.Instrumentation.AspNetCore
OpenTelemetry.Instrumentation.Http
OpenTelemetry.Exporter.OpenTelemetryProtocol
Azure.Monitor.OpenTelemetry.Exporter
Microsoft.Extensions.Diagnostics.HealthChecks
```

- [ ] **Step 3: Implement AddServiceDefaults extension method**
Configures: OpenTelemetry tracing + metrics, health check endpoints (`/health`, `/alive`), JSON logging.

- [ ] **Step 4: Add to solution and commit**
```bash
dotnet sln add src/EShop.ServiceDefaults
git add -A && git commit -m "feat: add service defaults with OpenTelemetry"
```

---

## Chunk 2: Catalog API (Cosmos DB)

### Task 2.1: Catalog API Project Setup

**Files:**
- Create: `src/EShop.CatalogApi/EShop.CatalogApi.csproj`
- Create: `src/EShop.CatalogApi/Program.cs`
- Create: `src/EShop.CatalogApi/Models/Product.cs`
- Create: `src/EShop.CatalogApi/Models/Category.cs`
- Create: `src/EShop.CatalogApi/Data/CatalogDbContext.cs`
- Create: `src/EShop.CatalogApi/Endpoints/CatalogEndpoints.cs`
- Create: `src/EShop.CatalogApi/Dockerfile`
- Create: `src/EShop.CatalogApi/appsettings.json`
- Create: `src/EShop.CatalogApi/appsettings.Development.json`

- [ ] **Step 1: Create web API project**
Run: `dotnet new webapi -n EShop.CatalogApi -o src/EShop.CatalogApi --use-minimal-apis`

- [ ] **Step 2: Add NuGet packages**
```
Microsoft.Azure.Cosmos
Microsoft.Extensions.Caching.StackExchangeRedis
```
References: EShop.Contracts, EShop.ServiceDefaults

- [ ] **Step 3: Implement Product and Category models**
Product: Id, Name, Description, Price, ImageUrl, CategoryId, Attributes (dictionary), StockQuantity
Category: Id, Name, Description

- [ ] **Step 4: Implement Cosmos DB context / repository**
CosmosClient setup, container for products and categories, partition key on CategoryId.

- [ ] **Step 5: Implement Minimal API endpoints**
```
GET  /api/catalog/products          - list/search products (with Redis caching)
GET  /api/catalog/products/{id}     - get product by id
GET  /api/catalog/categories        - list categories
POST /api/catalog/products          - create product (seed data)
PUT  /api/catalog/products/{id}     - update product
```

- [ ] **Step 6: Add Redis caching layer**
Cache product lists with 5-min TTL, invalidate on write.

- [ ] **Step 7: Configure Program.cs**
Wire up Cosmos DB, Redis, ServiceDefaults, Swagger, CORS.

- [ ] **Step 8: Write Dockerfile**
Multi-stage build: SDK for build, ASP.NET runtime for final image.

- [ ] **Step 9: Seed data endpoint**
POST /api/catalog/seed - populates demo products and categories.

- [ ] **Step 10: Add to solution and commit**
```bash
dotnet sln add src/EShop.CatalogApi
git add -A && git commit -m "feat: add Catalog API with Cosmos DB and Redis caching"
```

---

## Chunk 3: Cart API (Redis)

### Task 3.1: Cart API Implementation

**Files:**
- Create: `src/EShop.CartApi/EShop.CartApi.csproj`
- Create: `src/EShop.CartApi/Program.cs`
- Create: `src/EShop.CartApi/Models/Cart.cs`
- Create: `src/EShop.CartApi/Services/CartService.cs`
- Create: `src/EShop.CartApi/Endpoints/CartEndpoints.cs`
- Create: `src/EShop.CartApi/Dockerfile`

- [ ] **Step 1: Create web API project**
- [ ] **Step 2: Add Redis package, reference Contracts + ServiceDefaults**
- [ ] **Step 3: Implement Cart model**
Cart: BuyerId, Items (list of CartItem: ProductId, ProductName, UnitPrice, Quantity)

- [ ] **Step 4: Implement CartService**
Uses Redis (IDistributedCache) to store/retrieve cart as JSON. TTL 24 hours.

- [ ] **Step 5: Implement endpoints**
```
GET    /api/cart/{buyerId}          - get cart
POST   /api/cart/{buyerId}/items    - add item to cart
PUT    /api/cart/{buyerId}/items    - update item quantity
DELETE /api/cart/{buyerId}/items/{productId} - remove item
DELETE /api/cart/{buyerId}          - clear cart
POST   /api/cart/{buyerId}/checkout - checkout (calls Order API)
```

- [ ] **Step 6: Checkout calls Order API via HttpClient**
- [ ] **Step 7: Dockerfile + add to solution + commit**

---

## Chunk 4: Order API (Azure SQL + Service Bus Publisher)

### Task 4.1: Order API Implementation

**Files:**
- Create: `src/EShop.OrderApi/EShop.OrderApi.csproj`
- Create: `src/EShop.OrderApi/Program.cs`
- Create: `src/EShop.OrderApi/Models/Order.cs`
- Create: `src/EShop.OrderApi/Models/OrderItem.cs`
- Create: `src/EShop.OrderApi/Data/OrderDbContext.cs`
- Create: `src/EShop.OrderApi/Services/OrderService.cs`
- Create: `src/EShop.OrderApi/Services/ServiceBusPublisher.cs`
- Create: `src/EShop.OrderApi/Endpoints/OrderEndpoints.cs`
- Create: `src/EShop.OrderApi/Dockerfile`

- [ ] **Step 1: Create web API project**
- [ ] **Step 2: Add packages**
```
Microsoft.EntityFrameworkCore.SqlServer
Azure.Messaging.ServiceBus
```

- [ ] **Step 3: Implement Order + OrderItem models**
Order: Id, CustomerEmail, Status (Pending/Paid/Shipped/Cancelled), TotalAmount, Items, CreatedAt
OrderItem: Id, OrderId, ProductId, ProductName, UnitPrice, Quantity

- [ ] **Step 4: Implement EF Core DbContext with migrations**
- [ ] **Step 5: Implement OrderService**
Creates order, publishes OrderPlaced event to Service Bus topic.

- [ ] **Step 6: Implement ServiceBusPublisher**
Generic publisher that serializes events to JSON and sends to named topic.

- [ ] **Step 7: Implement endpoints**
```
POST /api/orders              - create order
GET  /api/orders/{id}         - get order by id
GET  /api/orders?email={email} - list orders by customer
PUT  /api/orders/{id}/status  - update status (internal)
```

- [ ] **Step 8: Dockerfile + add to solution + commit**

---

## Chunk 5: Payment API (Azure SQL + Service Bus Subscriber/Publisher)

### Task 5.1: Payment API Implementation

**Files:**
- Create: `src/EShop.PaymentApi/EShop.PaymentApi.csproj`
- Create: `src/EShop.PaymentApi/Program.cs`
- Create: `src/EShop.PaymentApi/Models/Payment.cs`
- Create: `src/EShop.PaymentApi/Data/PaymentDbContext.cs`
- Create: `src/EShop.PaymentApi/Services/PaymentProcessor.cs`
- Create: `src/EShop.PaymentApi/Workers/OrderPlacedHandler.cs`
- Create: `src/EShop.PaymentApi/Dockerfile`

- [ ] **Step 1: Create web API project**
- [ ] **Step 2: Implement Payment model**
Payment: Id, OrderId, Amount, Status (Pending/Completed/Failed), ProcessedAt

- [ ] **Step 3: Implement PaymentProcessor**
Simulated payment: random 1-3 second delay, 95% success rate. Updates payment status, publishes PaymentCompleted.

- [ ] **Step 4: Implement OrderPlacedHandler (BackgroundService)**
Subscribes to OrderPlaced topic, processes payment, publishes PaymentCompleted on success.

- [ ] **Step 5: Implement query endpoint**
```
GET /api/payments/{orderId} - get payment status for order
```

- [ ] **Step 6: Dockerfile + add to solution + commit**

---

## Chunk 6: Inventory API (Azure SQL + Service Bus Subscriber)

### Task 6.1: Inventory API Implementation

**Files:**
- Create: `src/EShop.InventoryApi/EShop.InventoryApi.csproj`
- Create: `src/EShop.InventoryApi/Program.cs`
- Create: `src/EShop.InventoryApi/Models/InventoryItem.cs`
- Create: `src/EShop.InventoryApi/Data/InventoryDbContext.cs`
- Create: `src/EShop.InventoryApi/Workers/PaymentCompletedHandler.cs`
- Create: `src/EShop.InventoryApi/Endpoints/InventoryEndpoints.cs`
- Create: `src/EShop.InventoryApi/Dockerfile`

- [ ] **Step 1: Create web API project**
- [ ] **Step 2: Implement InventoryItem model**
InventoryItem: Id, ProductId, QuantityAvailable, QuantityReserved, LastUpdated

- [ ] **Step 3: Implement PaymentCompletedHandler**
Subscribes to PaymentCompleted, decrements stock for order items.

- [ ] **Step 4: Implement endpoints**
```
GET  /api/inventory/{productId}    - get stock level
POST /api/inventory/{productId}    - set stock level (seed)
POST /api/inventory/reserve        - reserve stock (called during order)
```

- [ ] **Step 5: Dockerfile + add to solution + commit**

---

## Chunk 7: Notification Worker (Service Bus Consumer)

### Task 7.1: Notification Worker Implementation

**Files:**
- Create: `src/EShop.NotificationWorker/EShop.NotificationWorker.csproj`
- Create: `src/EShop.NotificationWorker/Program.cs`
- Create: `src/EShop.NotificationWorker/Workers/NotificationHandler.cs`
- Create: `src/EShop.NotificationWorker/Dockerfile`

- [ ] **Step 1: Create worker project**
Run: `dotnet new worker -n EShop.NotificationWorker -o src/EShop.NotificationWorker`

- [ ] **Step 2: Implement NotificationHandler**
Subscribes to PaymentCompleted topic. Logs order confirmation (simulating email send).

- [ ] **Step 3: Dockerfile + add to solution + commit**

---

## Chunk 8: Blazor WASM Frontend

### Task 8.1: Web SPA Implementation

**Files:**
- Create: `src/EShop.WebSpa/EShop.WebSpa.csproj`
- Create: `src/EShop.WebSpa/Program.cs`
- Create: `src/EShop.WebSpa/wwwroot/index.html`
- Create: `src/EShop.WebSpa/Layout/MainLayout.razor`
- Create: `src/EShop.WebSpa/Layout/NavMenu.razor`
- Create: `src/EShop.WebSpa/Pages/Home.razor`
- Create: `src/EShop.WebSpa/Pages/Catalog.razor`
- Create: `src/EShop.WebSpa/Pages/ProductDetail.razor`
- Create: `src/EShop.WebSpa/Pages/Cart.razor`
- Create: `src/EShop.WebSpa/Pages/Checkout.razor`
- Create: `src/EShop.WebSpa/Pages/OrderHistory.razor`
- Create: `src/EShop.WebSpa/Pages/OrderDetail.razor`
- Create: `src/EShop.WebSpa/Services/CatalogApiClient.cs`
- Create: `src/EShop.WebSpa/Services/CartApiClient.cs`
- Create: `src/EShop.WebSpa/Services/OrderApiClient.cs`
- Create: `src/EShop.WebSpa/Dockerfile`
- Create: `src/EShop.WebSpa/nginx.conf`

- [ ] **Step 1: Create Blazor WASM project**
Run: `dotnet new blazorwasm -n EShop.WebSpa -o src/EShop.WebSpa`

- [ ] **Step 2: Implement API client services**
Typed HttpClient services for Catalog, Cart, and Order APIs.

- [ ] **Step 3: Implement pages**
- Home: Featured products grid
- Catalog: Product listing with category filter, search
- ProductDetail: Product info, add to cart button
- Cart: Cart items, quantity controls, checkout button
- Checkout: Order summary, email input, place order
- OrderHistory: List orders by email
- OrderDetail: Order status, items, payment status

- [ ] **Step 4: Implement layout and navigation**
Clean e-commerce layout: header with nav + cart icon, main content, footer.

- [ ] **Step 5: Nginx config for SPA routing**
Serves static files, rewrites all routes to index.html for client-side routing.

- [ ] **Step 6: Dockerfile (multi-stage: SDK build + Nginx serve)**
- [ ] **Step 7: Add to solution and commit**

---

## Chunk 9: Docker Compose (Local Development)

### Task 9.1: Docker Compose for Local Dev

**Files:**
- Create: `docker-compose.yml`
- Create: `docker-compose.override.yml`

- [ ] **Step 1: Create docker-compose.yml**
All 7 services + local infrastructure:
- Cosmos DB Emulator (or use Azure free tier)
- Azure SQL Edge (Linux container)
- Redis
- Azure Service Bus (use connection to Azure, no local emulator)
Note: For local dev, use Azurite for storage and real Azure Service Bus (no local emulator exists).

- [ ] **Step 2: Create override with dev settings**
Debug ports, volume mounts, environment variables.

- [ ] **Step 3: Test full stack locally**
- [ ] **Step 4: Commit**

---

## Chunk 10: Bicep Infrastructure as Code

### Task 10.1: Bicep Modules

**Files:**
- Create: `deploy/bicep/main.bicep`
- Create: `deploy/bicep/main.bicepparam`
- Create: `deploy/bicep/modules/aks.bicep`
- Create: `deploy/bicep/modules/acr.bicep`
- Create: `deploy/bicep/modules/sql.bicep`
- Create: `deploy/bicep/modules/cosmosdb.bicep`
- Create: `deploy/bicep/modules/redis.bicep`
- Create: `deploy/bicep/modules/servicebus.bicep`
- Create: `deploy/bicep/modules/keyvault.bicep`
- Create: `deploy/bicep/modules/monitoring.bicep`
- Create: `deploy/bicep/modules/frontdoor.bicep`
- Create: `deploy/bicep/modules/networking.bicep`

- [ ] **Step 1: Create networking module**
VNet with subnets for AKS, private endpoints.

- [ ] **Step 2: Create AKS module**
2 node pools, workload identity enabled, Azure RBAC, Container Insights.

- [ ] **Step 3: Create ACR module**
Premium SKU (for private endpoint), admin disabled.

- [ ] **Step 4: Create SQL module**
Azure SQL Server + databases (orders, inventory). Firewall rules.

- [ ] **Step 5: Create Cosmos DB module**
Account + database + containers (products, categories).

- [ ] **Step 6: Create Redis module**
Azure Cache for Redis, Standard C1.

- [ ] **Step 7: Create Service Bus module**
Namespace + topics (order-placed, payment-completed) + subscriptions.

- [ ] **Step 8: Create Key Vault module**
Vault + access policies for AKS workload identity.

- [ ] **Step 9: Create monitoring module**
Log Analytics workspace + Application Insights + Azure Managed Grafana.

- [ ] **Step 10: Create Front Door module**
Front Door profile + endpoint + origin group pointing to AKS Ingress.

- [ ] **Step 11: Create main.bicep orchestrator**
Wires all modules together with parameter passing.

- [ ] **Step 12: Create parameter file**
`main.bicepparam` with environment-specific values.

- [ ] **Step 13: Commit**

---

## Chunk 11: Helm Charts

### Task 11.1: Shared Base Chart

**Files:**
- Create: `deploy/helm/ecommerce-common/Chart.yaml`
- Create: `deploy/helm/ecommerce-common/templates/deployment.yaml`
- Create: `deploy/helm/ecommerce-common/templates/service.yaml`
- Create: `deploy/helm/ecommerce-common/templates/hpa.yaml`
- Create: `deploy/helm/ecommerce-common/templates/networkpolicy.yaml`
- Create: `deploy/helm/ecommerce-common/templates/serviceaccount.yaml`
- Create: `deploy/helm/ecommerce-common/values.yaml`

- [ ] **Step 1: Create shared chart with common templates**
Deployment, Service, HPA, NetworkPolicy, ServiceAccount templates with value-driven configuration.

### Task 11.2: Per-Service Charts

**Files:**
- Create: `deploy/helm/{service}/Chart.yaml` (×7)
- Create: `deploy/helm/{service}/values.yaml` (×7)
- Create: `deploy/helm/{service}/values-dev.yaml` (×7)
- Create: `deploy/helm/{service}/values-prod.yaml` (×7)

- [ ] **Step 1: Create chart per service**
Each depends on ecommerce-common as a subchart. Service-specific values: image, ports, env vars, resource limits, scaling config.

- [ ] **Step 2: KEDA ScaledObject templates for Order API and Notification Worker**
- [ ] **Step 3: Commit**

---

## Chunk 12: Kubernetes Manifests & Flux GitOps

### Task 12.1: Kubernetes Infrastructure Manifests

**Files:**
- Create: `deploy/k8s/infrastructure/namespaces.yaml`
- Create: `deploy/k8s/infrastructure/ingress-nginx.yaml`
- Create: `deploy/k8s/infrastructure/network-policies.yaml`
- Create: `deploy/k8s/infrastructure/resource-quotas.yaml`
- Create: `deploy/k8s/infrastructure/keda.yaml`

### Task 12.2: Flux Configuration

**Files:**
- Create: `deploy/k8s/flux-system/gotk-sync.yaml`
- Create: `deploy/k8s/releases/dev/kustomization.yaml`
- Create: `deploy/k8s/releases/dev/{service}-release.yaml` (×7)
- Create: `deploy/k8s/releases/prod/kustomization.yaml`
- Create: `deploy/k8s/releases/prod/{service}-release.yaml` (×7)

- [ ] **Step 1: Create namespace + RBAC manifests**
- [ ] **Step 2: Create NGINX Ingress HelmRelease**
- [ ] **Step 3: Create KEDA HelmRelease**
- [ ] **Step 4: Create network policies (deny-all default + allow rules)**
- [ ] **Step 5: Create Flux HelmRelease per service per environment**
- [ ] **Step 6: Commit**

---

## Chunk 13: GitHub Actions CI/CD

### Task 13.1: Infrastructure Deployment Workflow

**Files:**
- Create: `.github/workflows/infra-deploy.yml`

- [ ] **Step 1: Create Bicep deployment workflow**
Triggers on push to `deploy/bicep/**`. Runs `az deployment sub create`. Uses OIDC for Azure auth.

### Task 13.2: Per-Service Build Workflows

**Files:**
- Create: `.github/workflows/build-catalog-api.yml`
- Create: `.github/workflows/build-cart-api.yml`
- Create: `.github/workflows/build-order-api.yml`
- Create: `.github/workflows/build-payment-api.yml`
- Create: `.github/workflows/build-inventory-api.yml`
- Create: `.github/workflows/build-notification-worker.yml`
- Create: `.github/workflows/build-web-spa.yml`

- [ ] **Step 1: Create reusable workflow template**
Build → test → Docker build → push to ACR → update Helm values in Git (image tag).

- [ ] **Step 2: Create per-service workflow calling the template**
Each triggers on changes to its `src/` folder.

- [ ] **Step 3: Commit**

---

## Chunk 14: Integration Testing & Final Validation

### Task 14.1: Local Integration Test

- [ ] **Step 1: docker compose up --build**
- [ ] **Step 2: Seed catalog data**
- [ ] **Step 3: Test full flow: browse → add to cart → checkout → verify order + payment + inventory update**
- [ ] **Step 4: Fix any issues**

### Task 14.2: Azure Deployment

- [ ] **Step 1: Run Bicep deployment**
- [ ] **Step 2: Push images to ACR**
- [ ] **Step 3: Bootstrap Flux on AKS**
- [ ] **Step 4: Verify all pods running**
- [ ] **Step 5: Test via Front Door URL**
- [ ] **Step 6: Final commit + tag v1.0**
