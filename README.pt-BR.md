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

Consulte dados fake gerados na subida, registre uma ordem só quando estoque, saldo e valor mínimo forem válidos, e envie a ordem para análise. Explore o contrato no Swagger, sem banco de dados.

---

## Como funciona

### Caminho da requisição

O tráfego HTTP chega no controller, o serviço de domínio aplica as regras e o repositório lê ou grava o store em memória.

```
Cliente  →  Controller  →  Serviço de domínio (Result<T>)  →  Repositório  →  DataStore
```

### Checagens da ordem de compra

`POST /ordemcompra` recusa a requisição se quantidade, estoque, valor mínimo ou saldo do cliente forem inválidos. Em caso de sucesso, desconta estoque e saldo e grava a ordem como `Solicitado`.

Veja [docs/architecture.pt-BR.md](docs/architecture.pt-BR.md) para o fluxo completo, as camadas e o modelo de status.

---

## O que tem nesta versão

| Área | Atualização |
|------|-------------|
| **Serviços de domínio** | Serviços dedicados de `Cliente`, `Produto` e `OrdemCompra` com interfaces |
| **Padrão Result** | Serviços e controllers devolvem `Result<T>` em vez de tratar falha como HTTP 200 |
| **Regras de compra** | Estoque, saldo do cliente e valor mínimo são validados antes de persistir |
| **Efeitos colaterais** | Registrar uma ordem atualiza `Saldo` do cliente e `Estoque` do produto |
| **Contrato HTTP** | 404 para recurso inexistente, 400 para identificador inválido, 201 para ordem criada |
| **Concorrência** | `DataStore` em memória usa um lock compartilhado nas leituras e gravações |
| **Fluxo de análise** | `PATCH /ordemcompra/{id}/analise` move a ordem de `Solicitado` para `EmAnalise` |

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

3. Abra o Swagger em [http://localhost:64928/swagger](http://localhost:64928/swagger).

O perfil Kestrel em `launchSettings.json` usa **http://localhost:64928**. Não há endpoint HTTPS no perfil padrão.

---

## Primeira requisição

**Opção A — Swagger (recomendado)**

1. Suba a API.
2. Abra `/swagger`.
3. Chame `GET /clientes` e `GET /produtos` para ver os dados gerados.
4. Copie um `cliente.id` e um `produto.id`.
5. Chame `POST /ordemcompra` com esses identificadores e uma quantidade.

**Opção B — curl**

```bash
curl http://localhost:64928/clientes
curl http://localhost:64928/produtos
```

```bash
curl -X POST http://localhost:64928/ordemcompra \
  -H "Content-Type: application/json" \
  -d "{\"clienteId\":\"0\",\"produtoId\":1,\"quantidadeSolicitada\":10}"
```

Os identificadores vêm do `UniqueIndex` do Bogus e mudam a cada subida do processo. Sempre liste clientes e produtos antes de criar uma ordem.

---

## Superfície da API

| Recurso | Objetivo |
|---------|----------|
| **Clientes** | Listar clientes gerados ou buscar um por id |
| **Produtos** | Listar produtos gerados ou buscar um por id numérico |
| **Ordens de compra** | Registrar uma ordem, consultar por id ou enviar para análise |

```
Listar clientes/produtos  →  POST /ordemcompra  →  GET /ordemcompra/{id}  →  PATCH .../analise
```

---

## Recursos principais

### Organização de domínio

- Uma pasta por agregado: `Clientes`, `Produtos`, `OrdensCompras`
- Repositório + serviço + interface em cada agregado
- Controllers magros: só mapeiam `Result<T>` para status HTTP

### Padrão Result

- `Result` e `Result<T>` em `Helpers/Result.cs`
- `IsSuccess` quando `Messages` está vazio
- Mensagens de falha voltam no corpo em 400/404

### Store em memória

- `DataStore` registrado como singleton
- Bogus gera 10 clientes e 5 produtos na subida
- Um `SyncRoot` compartilhado protege leituras e gravações

### Contrato HTTP

- JSON na entrada e na saída
- Swagger UI em `/swagger`
- `CreatedAtRoute` no `POST /ordemcompra` com sucesso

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
| Status | Ordens novas nascem como `Solicitado`; análise é um PATCH explícito |

**Reiniciar o processo apaga as ordens e restaura estoque e saldos gerados na subida.**

Veja [docs/architecture.pt-BR.md](docs/architecture.pt-BR.md) para a lista ordenada de validações.

---

## Requisitos

| Componente | Versão |
|------------|--------|
| SDK | [.NET Core 2.1](https://dotnet.microsoft.com/download/dotnet/2.1) |
| IDE (opcional) | Visual Studio 2017+ / Visual Studio Code |
| SO | Windows, Linux ou macOS |

Pacotes NuGet da API: `Microsoft.AspNetCore.App`, `Swashbuckle.AspNetCore` 6.1.4, `Bogus` 26.0.2.

---

## Endpoints

| Método | Caminho | Sucesso | Observação |
|--------|---------|---------|------------|
| `GET` | `/clientes` | 200 | Lista de clientes gerados |
| `GET` | `/clientes/{idCliente}` | 200 | 404 se o cliente não existir |
| `GET` | `/produtos` | 200 | Lista de produtos gerados |
| `GET` | `/produtos/{id}` | 200 | `id` precisa ser inteiro; 404 se não existir |
| `GET` | `/ordemcompra/{idOrdemCompra}` | 200 | 404 se a ordem não existir |
| `POST` | `/ordemcompra` | 201 | Corpo: `clienteId`, `produtoId`, `quantidadeSolicitada` |
| `PATCH` | `/ordemcompra/{idOrdemCompra}/analise` | 200 | Define o status como `EmAnalise` |

### Corpo do POST

```json
{
  "clienteId": "0",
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
| Clientes | 10 | Bogus: nome, endereço, saldo entre 100 e 1000 |
| Produtos | 5 | Bogus: nome, estoque 1000, compra mínima 500, preço unitário 1–100 |
| Ordens | 0 | Vazio até o `POST /ordemcompra` |

Não existe `connections.json` nem banco SQL. A persistência é só a memória do processo.

---

## Layout do repositório

```
Dojo/
├── src/DojoDDD.Api/
│   ├── Controllers/          Endpoints HTTP
│   ├── DojoDDD.Domain/       Agregados, serviços, repositórios
│   ├── Helpers/              Result / Result<T>
│   ├── Infrastructure/       DataStore em memória
│   ├── Models/               DTOs de requisição
│   └── Program.cs / Startup.cs
├── docs/                     Notas de arquitetura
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

---

## Licença

Licença MIT. Veja [LICENSE](LICENSE).

---

## Autor

[Edinaldosa2](https://github.com/Edinaldosa2)

Dojo DDD é uma **API de aprendizado**. Serve para praticar serviços DDD, o padrão Result e o mapeamento HTTP — não para substituir um catálogo ou checkout em produção.
