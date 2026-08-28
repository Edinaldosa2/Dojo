# Quick wins

Mudanças concretas desta iteração. Cada item corresponde a código (não a comentário de preenchimento).

## HTTP e rotas

1. Rotas canônicas sob `/api/v1`.
2. Ordens no recurso plural em kebab-case `ordens-compra`.
3. `GET /api/v1/health` devolve status, início em UTC, uptime e contagens.
4. `GET /api/v1/health/live` é sonda de liveness.
5. `GET /health` continua como alias curto do payload de saúde.
6. `HEAD` aceito nos GETs principais de recurso.
7. `OPTIONS` (não CORS) devolve `Allow` e HTTP 204.
8. Filtros de clientes: `nome`, `saldoMin`, `saldoMax`.
9. Filtro de produtos: `descricao`.
10. Filtros de ordens: `status`, `clienteId`, `produtoId`.
11. Paginação com `page` e `pageSize`.
12. Listas usam envelope `PagedResult<T>`.
13. Headers `X-Total-Count`, `X-Page` e `X-Page-Size`.
14. Ordenação `sort=campo` ou `sort=-campo`.
15. `pageSize` limitado a 100.
16. `POST` com sucesso devolve 201 e `Location: /api/v1/ordens-compra/{id}`.
17. Falhas distinguem 400 / 404 / 409 via `ResultKind`.
18. Corpo de erro uniforme `ApiProblemDetails`.
19. DataAnnotations no DTO de POST.
20. ModelState inválido vira `ValidationProblemDetails`.
21. Enums JSON como string.
22. `CancellationToken` nas actions, serviços e repositórios.
23. `X-Correlation-Id` aceito ou gerado e ecoado.
24. `X-API-Version: 1` em toda resposta.
25. CORS `SwaggerLocal` para origens do Swagger local.
26. Comentários XML entram no Swagger.
27. SwaggerDoc com título, versão, descrição e contato.
28. Filtro de operação documenta `X-Correlation-Id` e `Idempotency-Key`.
29. `[Produces("application/json")]` nos controllers.
30. `[Consumes("application/json")]` nas escritas.
31. `Idempotency-Key` no POST da ordem.
32. Aliases legados `/clientes`, `/produtos`, `/ordemcompra` (ocultos no Swagger).
33. `GET /api/v1/clientes/{id}/ordens-compra`.
34. `GET /api/v1/produtos/{id}/ordens-compra`.
35. `PATCH .../fechar`.
36. `PATCH .../cancelar`.
37. Ids string são trimados.
38. `GET /api/v1/ordens-compra` lista ordens.
39. Id de produto não numérico continua 400.

## Domínio

40. Factory `OrdemCompra.Criar`.
41. `Cliente.Criar` / `AtualizarDados` / débito e crédito de saldo.
42. `Produto.Criar` e movimentos de estoque.
43. Helpers de status (`PodeAnalisar`, `PodeFechar`, `PodeCancelar`).
44. Transições `Solicitado → EmAnalise → Fechado`; cancelar a partir de `Solicitado` ou `EmAnalise`.
45. Cancelar devolve estoque e saldo.
46. Fechar fora de `EmAnalise` retorna 409.
47. `ConsultarTodos` no repositório de ordens.
48. `Guard` para texto obrigatório e valores.
49. Valores monetários e estoque arredondados em 2 casas.
50. PATCH de cliente só em nome/endereço.
51. GET de saldo do cliente.
52. Mensagens de domínio em `Mensagens`.
53. Registro e transições sob um único lock (`IUnidadeDeTrabalho`).
54. `DateTime.UtcNow` na ordem.
55. Ids de produto começam em 1.
56. Lookup de cliente case-insensitive.
57. Preço unitário de seed R$ 50 para o sample de quantidade 10 atingir o mínimo.

## Infraestrutura e DX

58. Middleware global de exceção (ProblemDetails 500).
59. Log de method + path + status + duração.
60. Locale Bogus `pt_BR`.
61. `RandomSeed` 42 reproduzível.
62. Seed configurável em `appsettings.json`.
63. `.editorconfig`.
64. `launchSettings` abre `/swagger`.
65. Arquivo `DojoDDD.Api.http`.
66. `.gitignore` com TestResults, coverage e `.vscode`.
67. Swashbuckle **4.0.1** (compatível com netcoreapp2.1).
68. XML de documentação gerado; ausência do arquivo não derruba a API.
69. JSON camelCase, sem nulls, DateTime em UTC.
70. Seed preenche `Idade`.
71. Saldo inicial 500–5000 para o sample de compra passar.
72. `IdempotencyStore` em memória (dicionário concorrente).
73. Testes de domínio em `tests/DojoDDD.Tests`.
74. Helpers de paginação/ordenação compartilhados.
75. Controllers magros com `ApiControllerBase`.
