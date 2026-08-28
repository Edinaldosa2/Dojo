# Arquitetura

Dojo DDD é uma API ASP.NET Core organizada em três agregados: **Cliente**, **Produto** e **OrdemCompra**. Cada agregado tem repositório, serviço de domínio e controller HTTP. As rotas canônicas são versionadas em `/api/v1`.

## Fluxo de requisição

```
Cliente HTTP
    → Middleware (correlation id, log, exceção, CORS)
        → Controller (status HTTP, DTO, headers de paginação)
            → Serviço de domínio (regras, Result<T> + ResultKind)
                → Repositório (persistência em memória)
                    → DataStore (seed Bogus + lock / IUnidadeDeTrabalho)
```

## Camadas

| Camada | Responsabilidade |
|--------|------------------|
| **Controllers** | Interpretam rota/query/corpo e mapeiam `Result<T>` para 200/201/400/404/409 |
| **Serviços** | Validam identificadores, estoque, saldo, valor mínimo e transições de status |
| **Repositórios** | Leem e gravam listas no `DataStore` sob um lock compartilhado |
| **Helpers** | `Result` / `Result<T>` / `ResultKind`, `PagedResult<T>`, paginação e sort |
| **Infraestrutura** | `DataStore` singleton, idempotência, middleware, Swagger |

## Regras da ordem de compra

`OrdemCompraServico.RegistrarOrdemCompra` aplica as checagens dentro de um único lock:

1. `clienteId` é obrigatório e deve existir
2. `produtoId` deve ser maior que zero e deve existir
3. Quantidade solicitada deve ser maior que zero
4. Quantidade não pode ultrapassar o estoque do produto
5. `precoUnitario * quantidade` deve atingir `ValorMinimoDeCompra`
6. Valor da operação não pode ultrapassar o `Saldo` do cliente
7. Saldo do cliente e estoque do produto são atualizados; a ordem é gravada com status `Solicitado`

Repetir o `POST` com o mesmo `Idempotency-Key` devolve o id original sem debitar de novo.

## Modelo de status

| Status | Valor | Como chega |
|--------|------:|------------|
| `Solicitado` | 1 | `POST /api/v1/ordens-compra` |
| `EmAnalise` | 2 | `PATCH /api/v1/ordens-compra/{id}/analise` a partir de `Solicitado` |
| `Fechado` | 3 | `PATCH /api/v1/ordens-compra/{id}/fechar` a partir de `EmAnalise` |
| `Cancelado` | 4 | `PATCH /api/v1/ordens-compra/{id}/cancelar` a partir de `Solicitado` ou `EmAnalise` |

Cancelar devolve `Produto.Estoque` e `Cliente.Saldo`. Transição inválida retorna HTTP 409.

## Persistência

Não há banco de dados. O `DataStore` vive como singleton enquanto o processo está no ar. Os dados iniciais são gerados na construção (10 clientes, 5 produtos) com locale Bogus `pt_BR` e `RandomSeed` 42 por padrão. Reiniciar a API zera ordens, saldos e estoque.

Veja [quick-wins.pt-BR.md](quick-wins.pt-BR.md) para a lista completa de melhorias desta versão.
