# Architecture

Dojo DDD is an ASP.NET Core Web API organized around three aggregates: **Cliente**, **Produto**, and **OrdemCompra**. Each aggregate has a repository, a domain service, and an HTTP controller. Canonical HTTP routes are versioned under `/api/v1`.

## Request flow

```
HTTP client
    → Middleware (correlation id, logging, exception handler, CORS)
        → Controller (status codes, DTO mapping, pagination headers)
            → Domain service (business rules, Result<T> + ResultKind)
                → Repository (in-memory persistence)
                    → DataStore (Bogus seed + lock / IUnidadeDeTrabalho)
```

## Layers

| Layer | Responsibility |
|-------|----------------|
| **Controllers** | Parse route/query/body, map `Result<T>` to 200/201/400/404/409, set pagination headers |
| **Services** | Validate identifiers, stock, balance, minimum purchase value, and status transitions |
| **Repositories** | Read/write lists in `DataStore` under a shared lock |
| **Helpers** | `Result` / `Result<T>` / `ResultKind`, `PagedResult<T>`, pagination and sort |
| **Infrastructure** | Singleton `DataStore`, idempotency store, middleware, Swagger |

## Purchase-order rules

`OrdemCompraServico.RegistrarOrdemCompra` applies these checks inside a single lock:

1. `clienteId` is required and must exist
2. `produtoId` must be greater than zero and must exist
3. Requested quantity must be greater than zero
4. Requested quantity cannot exceed product stock
5. `precoUnitario * quantidade` must meet `ValorMinimoDeCompra`
6. Operation value cannot exceed client `Saldo`
7. Client balance and product stock are updated, then the order is stored with status `Solicitado`

Repeating `POST` with the same `Idempotency-Key` returns the original order id without mutating stock or balance again.

## Status model

| Status | Value | How it is reached |
|--------|------:|-------------------|
| `Solicitado` | 1 | `POST /api/v1/ordens-compra` |
| `EmAnalise` | 2 | `PATCH /api/v1/ordens-compra/{id}/analise` from `Solicitado` |
| `Fechado` | 3 | `PATCH /api/v1/ordens-compra/{id}/fechar` from `EmAnalise` |
| `Cancelado` | 4 | `PATCH /api/v1/ordens-compra/{id}/cancelar` from `Solicitado` or `EmAnalise` |

Cancel restores `Produto.Estoque` and `Cliente.Saldo`. Invalid transitions return HTTP 409.

## Persistence

There is no database. `DataStore` lives as a singleton for the process lifetime. Seed data is generated on construction (10 clients, 5 products) using Bogus locale `pt_BR` and `RandomSeed` 42 by default. Restarting the API resets orders, balances, and stock.

See [quick-wins.md](quick-wins.md) for the full list of API improvements in this version.
