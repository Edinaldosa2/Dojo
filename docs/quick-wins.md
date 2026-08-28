# Quick wins

Concrete changes shipped in this iteration. Each item maps to code (not comments-only).

## HTTP and routing

1. Canonical routes live under `/api/v1`.
2. Purchase orders use the plural kebab-case resource `ordens-compra`.
3. `GET /api/v1/health` returns process status, UTC start time, uptime, and collection counts.
4. `GET /api/v1/health/live` is a liveness probe.
5. `GET /health` remains as a short alias of the health payload.
6. `HEAD` is accepted on the main GET resource endpoints.
7. `OPTIONS` (non-CORS) returns `Allow: GET, POST, PATCH, HEAD, OPTIONS` with HTTP 204.
8. Client list filters: `nome`, `saldoMin`, `saldoMax`.
9. Product list filter: `descricao`.
10. Order list filters: `status`, `clienteId`, `produtoId`.
11. Pagination query params `page` and `pageSize`.
12. List responses use a `PagedResult<T>` envelope (`items`, `page`, `pageSize`, `totalCount`, `totalPages`).
13. List responses also send `X-Total-Count`, `X-Page`, and `X-Page-Size`.
14. Sorting via `sort=campo` or `sort=-campo` (descending).
15. `pageSize` is capped at 100 (`Paginacao.PageSizeMaximo`).
16. Successful `POST` returns 201 with `Location: /api/v1/ordens-compra/{id}`.
17. Failures distinguish 400 / 404 / 409 through `ResultKind`.
18. Error body is uniform `ApiProblemDetails` (`application/problem+json` on model-state and 500).
19. `RegistrarOrdemCompraRequest` uses DataAnnotations (`Required`, `Range`, `MaxLength`).
20. Invalid model state is mapped to `ValidationProblemDetails`.
21. Enums serialize as JSON strings (`StringEnumConverter` + Swagger `DescribeAllEnumsAsStrings`).
22. `CancellationToken` is threaded from actions through services and repositories.
23. `X-Correlation-Id` is accepted or generated and echoed on every response.
24. `X-API-Version: 1` is added on every response.
25. CORS policy `SwaggerLocal` allows the Kestrel / Swagger origins.
26. Controller XML comments are included in Swagger when the documentation file is present.
27. Swagger document has title, version, description, and contact.
28. Swagger operation filter documents `X-Correlation-Id` and `Idempotency-Key`.
29. Controllers declare `[Produces("application/json")]`.
30. Write actions declare `[Consumes("application/json")]`.
31. `Idempotency-Key` on `POST /api/v1/ordens-compra` replays the same order id.
32. Legacy aliases `/clientes`, `/produtos`, `/ordemcompra` stay working (hidden from Swagger).
33. `GET /api/v1/clientes/{id}/ordens-compra` lists a client’s orders.
34. `GET /api/v1/produtos/{id}/ordens-compra` lists a product’s orders.
35. `PATCH /api/v1/ordens-compra/{id}/fechar` closes an order in analysis.
36. `PATCH /api/v1/ordens-compra/{id}/cancelar` cancels an open order.
37. String identifiers are trimmed before lookup.
38. `GET /api/v1/ordens-compra` lists orders (the previous API could only fetch by id).
39. Invalid product ids that are not integers still return 400 (not a routing 404).

## Domain

40. `OrdemCompra.Criar` factory; public setters removed.
41. `Cliente.Criar` / `AtualizarDados` / `DebitarSaldo` / `CreditarSaldo`.
42. `Produto.Criar` / `DebitarEstoque` / `RestaurarEstoque` / `CalcularValorOperacao`.
43. Status helpers `PodeAnalisar`, `PodeFechar`, `PodeCancelar`, `EstaEncerrada`.
44. Transitions: `Solicitado → EmAnalise → Fechado`; cancel from `Solicitado` or `EmAnalise`.
45. Cancel restores product stock and client balance.
46. Close is rejected with 409 unless the order is `EmAnalise`.
47. `IOrdemCompraRepositorio.ConsultarTodos` supports listing and nested queries.
48. Shared `Guard` clauses for required text, positive ints, and non-negative decimals.
49. Money and stock amounts are rounded to 2 decimal places.
50. `PATCH /api/v1/clientes/{id}` updates name and/or address only.
51. `GET /api/v1/clientes/{id}/saldo` returns just the balance.
52. Portuguese domain messages live in `Mensagens` (single source).
53. Register, analyze, close, and cancel run inside `IUnidadeDeTrabalho` (one lock).
54. Order timestamps use `DateTime.UtcNow`.
55. Product ids start at 1 (no `UniqueIndex` 0).
56. Client id lookup is case-insensitive (same idea as orders).
57. Seed product unit price is R$ 50 so `quantidadeSolicitada: 10` meets the R$ 500 minimum.

## Infrastructure and DX

58. Global exception middleware returns ProblemDetails 500 without leaking stack traces.
59. Request logging writes method, path, status, and elapsed milliseconds.
60. Bogus locale is `pt_BR`.
61. `Seed:RandomSeed` (default 42) makes names/addresses reproducible.
62. Seed counts and locale are bound from `appsettings.json`.
63. `.editorconfig` for UTF-8, LF, and C# formatting.
64. `launchSettings.json` opens `/swagger` in the browser.
65. `DojoDDD.Api.http` contains ready-to-run REST Client samples.
66. `.gitignore` also ignores `.vscode/`, `TestResults/`, and coverage files.
67. Swashbuckle is pinned to **4.0.1**, which actually supports netcoreapp2.1 (6.x does not).
68. `GenerateDocumentationFile` is enabled; missing XML does not crash startup.
69. JSON uses camelCase, ignores nulls, and writes DateTime as UTC.
70. Seed also fills `Cliente.Idade`.
71. Client seed balances are 500–5000 so the sample order of 10 × R$ 50 can succeed.
72. `IdempotencyStore` is an in-memory concurrent dictionary.
73. Domain unit tests live in `tests/DojoDDD.Tests` (xUnit, netcoreapp2.1).
74. Pagination helpers (`Paginacao`, `Ordenacao`, `PagedResult`) are shared.
75. Controllers stay thin: `ApiControllerBase` maps `Result<T>` to HTTP.
