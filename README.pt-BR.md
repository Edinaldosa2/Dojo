<p align="center">
  <img src="img/Banner.svg" alt="Dojo DDD — API ASP.NET Core de clientes, produtos e ordens de compra" width="100%">
</p>

<p align="center">
  <strong>US</strong> <a href="README.md">English</a> |
  <strong>BR</strong> <a href="README.pt-BR.md">Português</a>
</p>

<p align="center">
  <a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-green.svg" alt="Licença"></a>
  <a href="https://dotnet.microsoft.com/download/dotnet/2.1"><img src="https://img.shields.io/badge/.NET%20Core-2.1-512BD4" alt=".NET Core 2.1"></a>
  <img src="https://img.shields.io/badge/ASP.NET%20Core-Web%20API-0078D6" alt="ASP.NET Core Web API">
  <img src="https://img.shields.io/badge/arquitetura-DDD-orange" alt="DDD">
  <a href="https://github.com/Edinaldosa2"><img src="https://img.shields.io/badge/author-Edinaldosa2-blue" alt="Autor"></a>
</p>

# Dojo DDD

**API ASP.NET Core de clientes, produtos e ordens de compra — um dojo de Domain-Driven Design.**

Dojo DDD é uma API **.NET Core 2.1** que modela um domínio pequeno de compras: **clientes** com saldo, **produtos** com estoque e valor mínimo, e **ordens de compra** que só são gravadas quando essas regras passam.

Consulte dados fake gerados na subida, registre uma ordem só quando estoque, saldo e valor mínimo forem válidos, e siga o ciclo análise → fechar, ou cancele (cancelar devolve estoque e saldo). Explore o contrato no Swagger, sem banco de dados.

As rotas canônicas ficam em **`/api/v1`**. Os caminhos antigos (`/clientes`, `/produtos`, `/ordemcompra`) continuam como alias.

---

## Como funciona

### Caminho da requisição

O tráfego HTTP passa pelo middleware, chega no controller, o serviço de domínio aplica as regras e o repositório lê ou grava o store em memória. Mutações usam um único lock.

```
Cliente  →  Middleware  →  Controller  →  Serviço de domínio (Result<T>)  →  Repositório  →  DataStore
```

### Checagens da ordem de compra

`POST /api/v1/ordens-compra` recusa a requisição se quantidade, estoque, valor mínimo ou saldo do cliente forem inválidos. Em caso de sucesso, desconta estoque e saldo e grava a ordem como `Solicitado`.

Veja [docs/architecture.pt-BR.md](docs/architecture.pt-BR.md) para o fluxo completo, as camadas e o modelo de status.

---

## O que tem nesta versão

| Área | Atualização |
|------|-------------|
| **Rotas** | Recursos versionados em `/api/v1`: `clientes`, `produtos`, `ordens-compra`, `health` |
| **Ciclo da ordem** | Listar, filtrar, fechar e cancelar (com estorno) além da análise |
| **Contrato HTTP** | Envelope de paginação + `X-Total-Count`, ProblemDetails, enums JSON, 201 Location, 409 em transição inválida |
| **Idempotência** | Header opcional `Idempotency-Key` no POST da ordem |
| **Seed** | Bogus `pt_BR`, `RandomSeed` 42, ids de produto a partir de 1, preço R$ 50 para o sample de 10 unidades atingir o mínimo de R$ 500 |
| **DX** | Swagger com XML e contato, CORS local, samples `.http`, correlation id, log de request |
| **Testes** | `tests/DojoDDD.Tests` (xUnit, netcoreapp2.1) |

A lista numerada das 75 mudanças está em [docs/quick-wins.pt-BR.md](docs/quick-wins.pt-BR.md).

---

## Índice

- [Como funciona](#como-funciona)
- [O que tem nesta versão](#o-que-tem-nesta-versão)
- [Clonar do Git](#clonar-do-git)
- [Executar a API](#executar-a-api)
- [Primeira requisição](#primeira-requisição)
- [Superfície da API](#superfície-da-api)
- [Recursos principais](#recursos-principais)
- [Regras de negócio](#regras-de-negócio)
- [Requisitos](#requisitos)
- [Endpoints](#endpoints)
- [Dados iniciais](#dados-iniciais)
- [Layout do repositório](#layout-do-repositório)
- [Documentação](#documentação)
- [Licença](#licença)

---

## Clonar do Git

```powershell
git clone https://github.com/Edinaldosa2/Dojo.git
cd Dojo
```

```bash
git clone https://github.com/Edinaldosa2/Dojo.git
cd Dojo
```

---

## Executar a API

1. Instale o [SDK do .NET Core 2.1](https://dotnet.microsoft.com/download/dotnet/2.1) se ainda não tiver.
2. Restaure e execute a partir da raiz do repositório:

```powershell
dotnet restore DojoDDD.sln
dotnet run --project src/DojoDDD.Api/DojoDDD.Api.csproj
```

3. Abra o Swagger em [http://localhost:64928/swagger](http://localhost:64928/swagger). O perfil Kestrel já abre o browser nessa URL.

O perfil Kestrel em `launchSettings.json` usa **http://localhost:64928**. Não há endpoint HTTPS no perfil padrão.

```powershell
dotnet test DojoDDD.sln
```

---

## Primeira requisição

**Opção A — Swagger (recomendado)**

1. Suba a API.
2. Abra `/swagger`.
3. Chame `GET /api/v1/health`, depois `GET /api/v1/clientes` e `GET /api/v1/produtos`.
4. Com o seed padrão, existem o cliente `"1"` e o produto `1`. Quantidade `10` atinge o mínimo de R$ 500 (preço unitário R$ 50).
5. Chame `POST /api/v1/ordens-compra` e em seguida `PATCH .../analise`, `PATCH .../fechar` ou `PATCH .../cancelar`.

**Opção B — curl**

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

As URLs antigas continuam válidas (`GET /clientes`, `POST /ordemcompra`, …). Prefira `/api/v1`. Há samples prontos em [`src/DojoDDD.Api/DojoDDD.Api.http`](src/DojoDDD.Api/DojoDDD.Api.http).

Os nomes do seed só mudam se você alterar `Seed:RandomSeed`. Os ids permanecem `"1"`–`"10"` nos clientes e `1`–`5` nos produtos.

---

## Superfície da API

| Recurso | Objetivo |
|---------|----------|
| **Health** | Liveness e contagens em memória |
| **Clientes** | Listar/filtrar, buscar, consultar saldo, atualizar nome/endereço, listar ordens do cliente |
| **Produtos** | Listar/filtrar, buscar, listar ordens do produto |
| **Ordens de compra** | Registrar, listar/filtrar, buscar, analisar, fechar ou cancelar |

```
GET clientes/produtos  →  POST /api/v1/ordens-compra  →  PATCH .../analise  →  PATCH .../fechar
                                                              ↘ PATCH .../cancelar (estorno)
```

---

## Recursos principais

### Organização de domínio

- Uma pasta por agregado: `Clientes`, `Produtos`, `OrdensCompras`
- Factories e helpers de status nos agregados
- Repositório + serviço + interface em cada agregado
- Controllers magros: só mapeiam `Result<T>` para status HTTP

### Padrão Result

- `Result` e `Result<T>` em `Helpers/Result.cs`
- `ResultKind` define 400 vs 404 vs 409
- `IsSuccess` quando `Messages` está vazio e o kind é sucesso

### Store em memória

- `DataStore` registrado como singleton
- Bogus `pt_BR` gera 10 clientes e 5 produtos na subida (seed 42)
- Mutações (registrar / cancelar) rodam em `IUnidadeDeTrabalho` (um lock)
- `IdempotencyStore` mapeia chave → id da ordem enquanto o processo vive

### Contrato HTTP

- JSON na entrada e na saída; enums como string
- Swagger UI em `/swagger`
- Envelope de paginação + `X-Total-Count`
- `Created` + `Location` no POST com sucesso
- ProblemDetails em validação e erro interno
- `X-Correlation-Id` em toda resposta

---

## Regras de negócio

A API é um **dojo**, não um sistema de faturamento. O serviço de compra ainda aplica checagens conservadoras antes de alterar estado.

| Regra | Comportamento |
|-------|---------------|
| Quantidade | Deve ser maior que zero |
| Estoque | A quantidade não pode ultrapassar `Produto.Estoque` |
| Valor mínimo | `precoUnitario * quantidade` deve atingir `ValorMinimoDeCompra` |
| Saldo | O valor da operação não pode ultrapassar `Cliente.Saldo` |
| Identificadores | Id inválido retorna 400; recurso inexistente retorna 404 |
| Status | `Solicitado → EmAnalise → Fechado`; cancelar a partir de `Solicitado` ou `EmAnalise` |
| Cancelar | Devolve estoque e saldo; transição inválida é 409 |
| Idempotência | O mesmo `Idempotency-Key` devolve o id original (HTTP 200 no replay) |

**Reiniciar o processo apaga as ordens e restaura estoque e saldos gerados na subida.**

Veja [docs/architecture.pt-BR.md](docs/architecture.pt-BR.md) para a lista ordenada de validações.

---

## Requisitos

| Componente | Versão |
|------------|--------|
| SDK | [.NET Core 2.1](https://dotnet.microsoft.com/download/dotnet/2.1) |
| IDE (opcional) | Visual Studio 2017+ / Visual Studio Code |
| SO | Windows, Linux ou macOS |

Pacotes NuGet da API: `Microsoft.AspNetCore.App`, `Swashbuckle.AspNetCore` 4.0.1, `Bogus` 26.0.2.

---

## Endpoints

Contrato canônico (`Accept: application/json`). Listas aceitam `page`, `pageSize` (máx. 100) e `sort`.

| Método | Caminho | Sucesso | Observação |
|--------|---------|---------|------------|
| `GET` | `/api/v1/health` | 200 | Uptime e contagens |
| `GET` | `/api/v1/health/live` | 200 | Liveness |
| `GET` | `/api/v1/clientes` | 200 | Filtros: `nome`, `saldoMin`, `saldoMax` |
| `GET` | `/api/v1/clientes/{id}` | 200 | 404 se o cliente não existir |
| `GET` | `/api/v1/clientes/{id}/saldo` | 200 | Só o saldo |
| `GET` | `/api/v1/clientes/{id}/ordens-compra` | 200 | Ordens do cliente |
| `PATCH` | `/api/v1/clientes/{id}` | 200 | Corpo: `nome` e/ou `endereco` |
| `GET` | `/api/v1/produtos` | 200 | Filtro: `descricao` |
| `GET` | `/api/v1/produtos/{id}` | 200 | `id` precisa ser inteiro; 404 se não existir |
| `GET` | `/api/v1/produtos/{id}/ordens-compra` | 200 | Ordens do produto |
| `GET` | `/api/v1/ordens-compra` | 200 | Filtros: `status`, `clienteId`, `produtoId` |
| `GET` | `/api/v1/ordens-compra/{id}` | 200 | 404 se a ordem não existir |
| `POST` | `/api/v1/ordens-compra` | 201 | Header `Idempotency-Key` opcional; replay é 200 |
| `PATCH` | `/api/v1/ordens-compra/{id}/analise` | 200 | `Solicitado` → `EmAnalise` |
| `PATCH` | `/api/v1/ordens-compra/{id}/fechar` | 200 | `EmAnalise` → `Fechado` |
| `PATCH` | `/api/v1/ordens-compra/{id}/cancelar` | 200 | Devolve estoque e saldo |

### Aliases legados

| Método | Caminho |
|--------|---------|
| `GET` | `/clientes`, `/clientes/{id}` |
| `GET` | `/produtos`, `/produtos/{id}` |
| `GET` | `/ordemcompra/{id}` |
| `POST` | `/ordemcompra` |
| `PATCH` | `/ordemcompra/{id}/analise` |
| `GET` | `/health` |

### Corpo do POST

```json
{
  "clienteId": "1",
  "produtoId": 1,
  "quantidadeSolicitada": 10
}
```

Mensagens típicas de 400 (em português, como a API devolve):

- `Quantidade solicitada deve ser maior que zero.`
- `Quantidade em estoque não suficiente para compra.`
- `Valor mínimo de compra não atendido.`
- `Cliente não possui saldo suficiente para compra.`

---

## Dados iniciais

| Coleção | Quantidade | Geração |
|---------|-----------:|---------|
| Clientes | 10 | Bogus `pt_BR`: ids `"1"`–`"10"`, nome, endereço, idade, saldo 500–5000 |
| Produtos | 5 | Nomes Bogus; ids `1`–`5`; estoque 1000; preço 50; compra mínima 500 |
| Ordens | 0 | Vazio até o `POST /api/v1/ordens-compra` |

Configurado em `appsettings.json` na seção `Seed` (`Locale`, `RandomSeed`, `Clientes`, `Produtos`).

Não existe `connections.json` nem banco SQL. A persistência é só a memória do processo.

---

## Layout do repositório

```
Dojo/
├── src/DojoDDD.Api/
│   ├── Controllers/          Endpoints HTTP (v1 + aliases)
│   ├── DojoDDD.Domain/       Agregados, serviços, repositórios
│   ├── Helpers/              Result / PagedResult / paginação
│   ├── Infrastructure/       DataStore, middleware, filtros Swagger
│   ├── Models/               DTOs de request/query
│   ├── DojoDDD.Api.http      Samples REST Client
│   └── Program.cs / Startup.cs
├── tests/DojoDDD.Tests/      Testes de domínio
├── docs/                     Arquitetura + quick wins
├── img/                      Banner do README
├── DojoDDD.sln
├── LICENSE
├── README.md
└── README.pt-BR.md
```

---

## Documentação

| Documento | Descrição |
|-----------|-----------|
| [docs/architecture.md](docs/architecture.md) | Camadas, regras de compra e modelo de status |
| [docs/architecture.pt-BR.md](docs/architecture.pt-BR.md) | O mesmo documento em português |
| [docs/quick-wins.md](docs/quick-wins.md) | 75 mudanças concretas de API/domínio/DX |
| [docs/quick-wins.pt-BR.md](docs/quick-wins.pt-BR.md) | A mesma lista em português |

---

## Licença

Licença MIT. Veja [LICENSE](LICENSE).

---

## Autor

[Edinaldosa2](https://github.com/Edinaldosa2)

Dojo DDD é uma **API de aprendizado**. Serve para praticar serviços DDD, o padrão Result e o mapeamento HTTP — não para substituir um catálogo ou checkout em produção.
