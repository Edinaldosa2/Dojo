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

Browse seeded fake data, register an order only when stock, balance and the minimum value all pass, then move the order into analysis. Explore the contract in Swagger without a database.

---

## How it works

### Request path

HTTP traffic hits a controller, a domain service applies the rules, and a repository reads or writes the in-memory store.

```
Client  →  Controller  →  Domain service (Result<T>)  →  Repository  →  DataStore
```

### Purchase-order checks

`POST /ordemcompra` rejects the request unless quantity, stock, minimum purchase value and client balance are all valid. On success it deducts stock and balance, then stores the order as `Solicitado`.

See [docs/architecture.md](docs/architecture.md) for the full flow, layers, and status model.

---

## What's in this version

| Area | Update |
|------|--------|
| **Domain services** | Dedicated `Cliente`, `Produto`, and `OrdemCompra` services with interfaces |
| **Result pattern** | Services and controllers return `Result<T>` instead of leaking exceptions as HTTP 200 |
| **Purchase rules** | Stock, client balance, and minimum purchase value are validated before persist |
| **Side effects** | Registering an order updates client `Saldo` and product `Estoque` |
| **HTTP contract** | 404 for missing resources, 400 for invalid identifiers, 201 for created orders |
| **Thread safety** | In-memory `DataStore` uses a shared lock on reads and writes |
| **Analysis flow** | `PATCH /ordemcompra/{id}/analise` moves an order from `Solicitado` to `EmAnalise` |

---

## Table of Contents

- [How it works](#how-it-works)
- [What's in this version](#whats-in-this-version)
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

3. Open Swagger at [http://localhost:64928/swagger](http://localhost:64928/swagger).

The Kestrel profile in `launchSettings.json` binds **http://localhost:64928**. There is no HTTPS endpoint in the default profile.

---

## First request

**Option A — Use Swagger (recommended)**

1. Start the API.
2. Open `/swagger`.
3. Call `GET /clientes` and `GET /produtos` to inspect the seed data.
4. Copy a `cliente.id` and a `produto.id`.
5. Call `POST /ordemcompra` with those identifiers and a quantity.

**Option B — Use curl**

```bash
curl http://localhost:64928/clientes
curl http://localhost:64928/produtos
```

```bash
curl -X POST http://localhost:64928/ordemcompra \
  -H "Content-Type: application/json" \
  -d "{\"clienteId\":\"0\",\"produtoId\":1,\"quantidadeSolicitada\":10}"
```

Seed identifiers come from Bogus `UniqueIndex` and change every process start. Always list clients and products before posting an order.

---

## API surface

| Resource | Purpose |
|----------|---------|
| **Clientes** | List seeded clients or fetch one by id |
| **Produtos** | List seeded products or fetch one by numeric id |
| **Ordens de compra** | Register an order, fetch it by id, or move it to analysis |

```
List clients/products  →  POST /ordemcompra  →  GET /ordemcompra/{id}  →  PATCH .../analise
```

---

## Key features

### Domain layout

- One folder per aggregate: `Clientes`, `Produtos`, `OrdensCompras`
- Repository + service + interface on each aggregate
- Controllers stay thin: they map `Result<T>` to HTTP status codes

### Result pattern

- `Result` and `Result<T>` live in `Helpers/Result.cs`
- `IsSuccess` when `Messages` is empty
- Failure messages are returned as the HTTP body on 400/404

### In-memory store

- `DataStore` is registered as a singleton
- Bogus generates 10 clients and 5 products on startup
- A shared `SyncRoot` lock protects list reads and writes

### HTTP contract

- JSON in and out
- Swagger UI at `/swagger`
- `CreatedAtRoute` on a successful `POST /ordemcompra`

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
| Status | New orders start as `Solicitado`; analysis is an explicit PATCH |

**Restarting the process wipes orders and restores seed stock and balances.**

See [docs/architecture.md](docs/architecture.md) for the ordered validation list.

---

## Requirements

| Component | Version |
|-----------|---------|
| SDK | [.NET Core 2.1](https://dotnet.microsoft.com/download/dotnet/2.1) |
| IDE (optional) | Visual Studio 2017+ / Visual Studio Code |
| OS | Windows, Linux, or macOS |

NuGet packages used by the API: `Microsoft.AspNetCore.App`, `Swashbuckle.AspNetCore` 6.1.4, `Bogus` 26.0.2.

---

## Endpoints

| Method | Path | Success | Notes |
|--------|------|---------|-------|
| `GET` | `/clientes` | 200 | Seeded client list |
| `GET` | `/clientes/{idCliente}` | 200 | 404 when the client does not exist |
| `GET` | `/produtos` | 200 | Seeded product list |
| `GET` | `/produtos/{id}` | 200 | `id` must be an integer; 404 when missing |
| `GET` | `/ordemcompra/{idOrdemCompra}` | 200 | 404 when the order does not exist |
| `POST` | `/ordemcompra` | 201 | Body: `clienteId`, `produtoId`, `quantidadeSolicitada` |
| `PATCH` | `/ordemcompra/{idOrdemCompra}/analise` | 200 | Sets status to `EmAnalise` |

### POST body

```json
{
  "clienteId": "0",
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
| Clients | 10 | Bogus: name, address, balance between 100 and 1000 |
| Products | 5 | Bogus: product name, stock 1000, minimum purchase 500, unit price 1–100 |
| Orders | 0 | Empty until `POST /ordemcompra` |

There is no `connections.json` and no SQL database. Persistence is process memory only.

---

## Repository layout

```
Dojo/
├── src/DojoDDD.Api/
│   ├── Controllers/          HTTP endpoints
│   ├── DojoDDD.Domain/       Aggregates, services, repositories
│   ├── Helpers/              Result / Result<T>
│   ├── Infrastructure/       In-memory DataStore
│   ├── Models/               Request DTOs
│   └── Program.cs / Startup.cs
├── docs/                     Architecture notes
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

---

## License

MIT License. See [LICENSE](LICENSE).

---

## Author

[Edinaldosa2](https://github.com/Edinaldosa2)

Dojo DDD is a **learning API**. It helps you practice DDD services, a Result pattern, and HTTP mapping — not replace a catalog or checkout system in production.
