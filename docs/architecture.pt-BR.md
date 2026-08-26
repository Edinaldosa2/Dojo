# Arquitetura

Dojo DDD é uma API ASP.NET Core organizada em três agregados: **Cliente**, **Produto** e **OrdemCompra**. Cada agregado tem repositório, serviço de domínio e controller HTTP.

## Fluxo de requisição

```
Cliente HTTP
    → Controller (status HTTP, mapeamento de DTO)
        → Serviço de domínio (regras de negócio, Result<T>)
            → Repositório (persistência em memória)
                → DataStore (seed Bogus + lock)
```

## Camadas

| Camada | Responsabilidade |
|--------|------------------|
| **Controllers** | Interpretam rota/corpo e mapeiam `Result<T>` para HTTP 200/201/400/404 |
| **Serviços** | Validam identificadores, estoque, saldo e valor mínimo de compra |
| **Repositórios** | Leem e gravam listas no `DataStore` sob um lock compartilhado |
| **Helpers** | `Result` / `Result<T>` para sucesso ou conjunto de mensagens |
| **Infraestrutura** | `DataStore` singleton com dados fake gerados pelo Bogus |

## Regras da ordem de compra

`OrdemCompraServico.RegistrarOrdemCompra` aplica as checagens nesta ordem:

1. `clienteId` é obrigatório e deve existir
2. `produtoId` deve ser maior que zero e deve existir
3. Quantidade solicitada deve ser maior que zero
4. Quantidade não pode ultrapassar o estoque do produto
5. `precoUnitario * quantidade` deve atingir `ValorMinimoDeCompra`
6. Valor da operação não pode ultrapassar o `Saldo` do cliente
7. Saldo do cliente e estoque do produto são atualizados; a ordem é gravada com status `Solicitado`

## Modelo de status

| Status | Valor | Significado |
|--------|------:|-------------|
| `Solicitado` | 1 | Criado por `POST /ordemcompra` |
| `EmAnalise` | 2 | Definido por `PATCH /ordemcompra/{id}/analise` |
| `Fechado` | 3 | Reservado para um fluxo futuro de fechamento |
| `Cancelado` | 4 | Reservado para um fluxo futuro de cancelamento |

## Persistência

Não há banco de dados. O `DataStore` vive como singleton enquanto o processo está no ar. Os dados iniciais são gerados na construção (10 clientes, 5 produtos). Reiniciar a API zera ordens, saldos e estoque.
