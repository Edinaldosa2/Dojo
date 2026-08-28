<p align="center">
  <img src="img/Banner.svg" alt="Dojo DDD — ASP.NET Core API for clients, products and purchase orders" width="100%">
</p>

<p align="center">
  <strong>US</strong> <a href="README.md">English</a> |
  <strong>BR</strong> <a href="README.pt-BR.md">Português</a>
</p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-green.svg" alt="License"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet/2.1"><img src="https://img.shields.io/badge/.NET%20Core-2.1-512BD4" alt=".NET Core 2.1"></a>
  <img src="https://img.shields.io/badge/ASP.NET%20Core-Web%20API-0078D6" alt="ASP.NET Core Web API">
  <img src="https://img.shields.io/badge/architecture-DDD-orange" alt="DDD">
  <a href="https://github.com/Edinaldosa2"><img src="https://img.shields.io/badge/author-Edinaldosa2-blue" alt="Author"></a>
</p>

# Dojo DDD

**ASP.NET Core Web API for clients, products and purchase orders — built as a Domain-Driven Design dojo.**

Dojo DDD is a **.NET Core 2.1** API that models a small purchasing domain: **clients** with a cash balance, **products** with stock and a minimum purchase value, and **purchase orders** that apply those rules before they are stored.

Browse seeded fake data, register an order only when stock, balance and the minimum value all pass, then move it through analysis, close, or cancel (cancel restores stock and balance). Explore the contract in Swagger without a database.

Canonical routes live under **`/api/v1`**. The previous paths (`/clientes`, `/produtos`, `/ordemcompra`) still work as aliases.

---

## How it works

### Request path

HTTP traffic hits middleware, then a controller. A domain service applies the rules. A repository reads or writes the in-memory store under a single lock for mutations.

```
Client  →  Middleware  →  Controller  →  Domain service (Result<T>)  →  Repository  →  DataStore
```

### Purchase-order checks

`POST /api/v1/ordens-compra` rejects the request unless quantity, stock, minimum purchase value and client balance are all valid. On success it deducts stock and balance, then stores the order as `Solicitado`.

See [docs/architecture.md](docs/architecture.md) for the full flow, layers, and status model.

---

## What's new

| Area | Update |
|------|--------|
| **Routing** | Versioned `/api/v1` resources: `clientes`, `produtos`, `ordens-compra`, `health` |
| **Order lifecycle** | List, filter, close, and cancel (with restock + refund) on top of analysis |
| **HTTP contract** | Pagination envelope + `X-Total-Count`, ProblemDetails, JSON enums, 201 Location, 409 on bad transitions |
| **Idempotency** | Optional `Idempotency-Key` on POST order |
| **Seed** | Bogus `pt_BR`, `RandomSeed` 42, product ids from 1, unit price R$ 50 so the sample order of 10 units meets the R$ 500 minimum |
| **DX** | Swagger XML + contact, CORS for local Swagger, `.http` samples, correlation id, request logging |
| **Tests** | `tests/DojoDDD.Tests` (xUnit, netcoreapp2.1) covering rules, transitions, pagination, and seed |

The numbered list of 75 concrete changes is in [docs/quick-wins.md](docs/quick-wins.md).

---

## Table of Contents

- [How it works](#how-it-works)
- [What's new](#whats-new)
- [Clone from Git](#clone-from-git)
- [Run the API](#run-the-api)
- [First request](#first-request)
- [API surface](#api-surface)
- [Key features](#key-features)
- [Business rules](#business-rules)
- [Requirements](#requirements)
- [Endpoints](#endpoints)
- [Seed data](#seed-data)
- [Repository layout](#repository-layout)
- [Documentation](#documentation)
- [License](#license)

---

## Clone from Git

```powershell
git clone https://github.com/Edinaldosa2/Dojo.git
cd Dojo
```

```bash
git clone https://github.com/Edinaldosa2/Dojo.git
cd Dojo
```

---

## Run the API

1. Install the [.NET Core 2.1 SDK](https://dotnet.microsoft.com/download/dotnet/2.1) if it is not already on your machine.
2. Restore and run from the repository root:

```powershell
dotnet restore DojoDDD.sln
dotnet run --project src/DojoDDD.Api/DojoDDD.Api.csproj
```

3. Open Swagger at [http://localhost:64928/swagger](http://localhost:64928/swagger). The Kestrel profile launches the browser there.

The Kestrel profile in `launchSettings.json` binds **http://localhost:64928**. There is no HTTPS endpoint in the default profile.

```powershell
dotnet test DojoDDD.sln
```

---

## First request

**Option A — Use Swagger (recommended)**

1. Start the API.
2. Open `/swagger`.
3. Call `GET /api/v1/health`, then `GET /api/v1/clientes` and `GET /api/v1/produtos`.
4. With the default seed, client `"1"` and product `1` exist. Quantity `10` meets the R$ 500 minimum (unit price is R$ 50).
5. Call `POST /api/v1/ordens-compra`, then `PATCH .../analise`, `PATCH .../fechar`, or `PATCH .../cancelar`.

**Option B — Use curl**

```bash
curl http://localhost:64928/api/v1/health
curl "http://localhost:64928/api/v1/clientes?page=1&pageSize=20&sort=nome"
curl http://localhost:64928/api/v1/produtos
```

```bash
curl -X POST http://localhost:64928/api/v1/ordens-compra \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: pedido-1" \
  -d "{\"clienteId\":\"1\",\"produtoId\":1,\"quantidadeSolicitada\":10}"
```

The previous URLs still work (`GET /clientes`, `POST /ordemcompra`, …). Prefer `/api/v1`. Ready-made requests also live in [`src/DojoDDD.Api/DojoDDD.Api.http`](src/DojoDDD.Api/DojoDDD.Api.http).

Seed names change only if you change `Seed:RandomSeed`. Identifiers stay `"1"`–`"10"` for clients and `1`–`5` for products.

---

## API surface

| Resource | Purpose |
|----------|---------|
| **Health** | Liveness plus in-memory counts |
| **Clientes** | List/filter clients, fetch one, read saldo, patch name/address, list a client’s orders |
| **Produtos** | List/filter products, fetch one, list a product’s orders |
| **Ordens de compra** | Register, list/filter, fetch, send to analysis, close, or cancel |

```
GET clientes/produtos  →  POST /api/v1/ordens-compra  →  PATCH .../analise  →  PATCH .../fechar
                                                              ↘ PATCH .../cancelar (restock + refund)
```

---

## Key features

### Domain layout

- One folder per aggregate: `Clientes`, `Produtos`, `OrdensCompras`
- Factory methods and status helpers on the aggregates
- Repository + service + interface on each aggregate
- Controllers stay thin: they map `Result<T>` to HTTP status codes

### Result pattern

- `Result` and `Result<T>` live in `Helpers/Result.cs`
- `ResultKind` drives 400 vs 404 vs 409
- `IsSuccess` when `Messages` is empty and kind is success

### In-memory store

- `DataStore` is registered as a singleton
- Bogus `pt_BR` generates 10 clients and 5 products on startup (seed 42)
- Mutations (register / cancel) run inside `IUnidadeDeTrabalho` (one lock)
- `IdempotencyStore` maps key → order id for the process lifetime

### HTTP contract

- JSON in and out; enums as strings
- Swagger UI at `/swagger`
- Pagination envelope + `X-Total-Count`
- `Created` + `Location` on a successful POST
- ProblemDetails on validation and server errors
- `X-Correlation-Id` on every response

---

## Business rules

The API is a **dojo**, not a production billing system. The purchase service still enforces conservative checks before it mutates state.

| Rule | Behavior |
|------|----------|
| Quantity | Must be greater than zero |
| Stock | Requested quantity cannot exceed `Produto.Estoque` |
| Minimum value | `precoUnitario * quantidade` must reach `ValorMinimoDeCompra` |
| Balance | Operation value cannot exceed `Cliente.Saldo` |
| Identifiers | Missing or invalid ids return 400; unknown resources return 404 |
| Status | `Solicitado → EmAnalise → Fechado`; cancel from `Solicitado` or `EmAnalise` |
| Cancel | Restores stock and client balance; invalid transition is 409 |
| Idempotency | Same `Idempotency-Key` returns the original order id (HTTP 200 on replay) |

**Restarting the process wipes orders and restores seed stock and balances.**

See [docs/architecture.md](docs/architecture.md) for the ordered validation list.

---

## Requirements

| Component | Version |
|-----------|---------|
| SDK | [.NET Core 2.1](https://dotnet.microsoft.com/download/dotnet/2.1) |
| IDE (optional) | Visual Studio 2017+ / Visual Studio Code |
| OS | Windows, Linux, or macOS |

NuGet packages used by the API: `Microsoft.AspNetCore.App`, `Swashbuckle.AspNetCore` 4.0.1, `Bogus` 26.0.2.

---

## Endpoints

Canonical contract (`Accept: application/json`). Lists accept `page`, `pageSize` (max 100), and `sort`.

| Method | Path | Success | Notes |
|--------|------|---------|-------|
| `GET` | `/api/v1/health` | 200 | Uptime and collection counts |
| `GET` | `/api/v1/health/live` | 200 | Liveness |
| `GET` | `/api/v1/clientes` | 200 | Filters: `nome`, `saldoMin`, `saldoMax` |
| `GET` | `/api/v1/clientes/{id}` | 200 | 404 when the client does not exist |
| `GET` | `/api/v1/clientes/{id}/saldo` | 200 | Balance only |
| `GET` | `/api/v1/clientes/{id}/ordens-compra` | 200 | Nested order list |
| `PATCH` | `/api/v1/clientes/{id}` | 200 | Body: `nome` and/or `endereco` |
| `GET` | `/api/v1/produtos` | 200 | Filter: `descricao` |
| `GET` | `/api/v1/produtos/{id}` | 200 | `id` must be an integer; 404 when missing |
| `GET` | `/api/v1/produtos/{id}/ordens-compra` | 200 | Nested order list |
| `GET` | `/api/v1/ordens-compra` | 200 | Filters: `status`, `clienteId`, `produtoId` |
| `GET` | `/api/v1/ordens-compra/{id}` | 200 | 404 when the order does not exist |
| `POST` | `/api/v1/ordens-compra` | 201 | Header `Idempotency-Key` optional; replay is 200 |
| `PATCH` | `/api/v1/ordens-compra/{id}/analise` | 200 | `Solicitado` → `EmAnalise` |
| `PATCH` | `/api/v1/ordens-compra/{id}/fechar` | 200 | `EmAnalise` → `Fechado` |
| `PATCH` | `/api/v1/ordens-compra/{id}/cancelar` | 200 | Restores stock and saldo |

### Legacy aliases

| Method | Path |
|--------|------|
| `GET` | `/clientes`, `/clientes/{id}` |
| `GET` | `/produtos`, `/produtos/{id}` |
| `GET` | `/ordemcompra/{id}` |
| `POST` | `/ordemcompra` |
| `PATCH` | `/ordemcompra/{id}/analise` |
| `GET` | `/health` |

### POST body

```json
{
  "clienteId": "1",
  "produtoId": 1,
  "quantidadeSolicitada": 10
}
```

Typical 400 messages (Portuguese, as returned by the API):

- `Quantidade solicitada deve ser maior que zero.`
- `Quantidade em estoque não suficiente para compra.`
- `Valor mínimo de compra não atendido.`
- `Cliente não possui saldo suficiente para compra.`

---

## Seed data

| Collection | Count | Generator |
|------------|------:|-----------|
| Clients | 10 | Bogus `pt_BR`: ids `"1"`–`"10"`, name, address, age, balance 500–5000 |
| Products | 5 | Bogus names; ids `1`–`5`; stock 1000; unit price 50; minimum purchase 500 |
| Orders | 0 | Empty until `POST /api/v1/ordens-compra` |

Configured in `appsettings.json` under `Seed` (`Locale`, `RandomSeed`, `Clientes`, `Produtos`).

There is no `connections.json` and no SQL database. Persistence is process memory only.

---

## Repository layout

```
Dojo/
├── src/DojoDDD.Api/
│   ├── Controllers/          HTTP endpoints (v1 + legacy aliases)
│   ├── DojoDDD.Domain/       Aggregates, services, repositories
│   ├── Helpers/              Result / PagedResult / pagination
│   ├── Infrastructure/       DataStore, middleware, Swagger filters
│   ├── Models/               Request/query DTOs
│   ├── DojoDDD.Api.http      REST Client samples
│   └── Program.cs / Startup.cs
├── tests/DojoDDD.Tests/      Domain unit tests
├── docs/                     Architecture + quick wins
├── img/                      README banner
├── DojoDDD.sln
├── LICENSE
├── README.md
└── README.pt-BR.md
```

---

## Documentation

| Document | Description |
|----------|-------------|
| [docs/architecture.md](docs/architecture.md) | Layers, purchase rules, and status model |
| [docs/architecture.pt-BR.md](docs/architecture.pt-BR.md) | Same document in Portuguese |
| [docs/quick-wins.md](docs/quick-wins.md) | 75 concrete API/domain/DX changes |
| [docs/quick-wins.pt-BR.md](docs/quick-wins.pt-BR.md) | Same list in Portuguese |

---

## License

MIT License. See [LICENSE](LICENSE).

---

## Author

[Edinaldosa2](https://github.com/Edinaldosa2)

Dojo DDD is a **learning API**. It helps you practice DDD services, a Result pattern, and HTTP mapping — not replace a catalog or checkout system in production.
