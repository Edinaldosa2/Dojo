# Architecture

Dojo DDD is an ASP.NET Core Web API organized around three aggregates: **Cliente**, **Produto**, and **OrdemCompra**. Each aggregate has a repository, a domain service, and an HTTP controller.

## Request flow

```
HTTP client
    → Controller (status codes, DTO mapping)
        → Domain service (business rules, Result<T>)
            → Repository (in-memory persistence)
                → DataStore (Bogus seed + lock)
```

## Layers

| Layer | Responsibility |
|-------|----------------|
| **Controllers** | Parse route/body input, map `Result<T>` to HTTP 200/201/400/404 |
| **Services** | Validate identifiers, stock, balance, and minimum purchase value |
| **Repositories** | Read/write lists in `DataStore` under a shared lock |
| **Helpers** | `Result` / `Result<T>` for success or a set of messages |
| **Infrastructure** | Singleton `DataStore` seeded with Bogus fake data |

## Purchase-order rules

`OrdemCompraServico.RegistrarOrdemCompra` applies these checks in order:

1. `clienteId` is required and must exist
2. `produtoId` must be greater than zero and must exist
3. Requested quantity must be greater than zero
4. Requested quantity cannot exceed product stock
5. `precoUnitario * quantidade` must meet `ValorMinimoDeCompra`
6. Operation value cannot exceed client `Saldo`
7. Client balance and product stock are updated, then the order is stored with status `Solicitado`

## Status model

| Status | Value | Meaning |
|--------|------:|---------|
| `Solicitado` | 1 | Created by `POST /ordemcompra` |
| `EmAnalise` | 2 | Set by `PATCH /ordemcompra/{id}/analise` |
| `Fechado` | 3 | Reserved for a later close flow |
| `Cancelado` | 4 | Reserved for a later cancel flow |

## Persistence

There is no database. `DataStore` lives as a singleton for the process lifetime. Seed data is generated on construction (10 clients, 5 products). Restarting the API resets orders, balances, and stock.
