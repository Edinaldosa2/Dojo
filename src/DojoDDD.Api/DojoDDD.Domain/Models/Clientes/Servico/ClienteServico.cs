using DojoDDD.Api.DojoDDD.Domain.Common;
using DojoDDD.Api.Helpers;
using DojoDDD.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Clientes
{
    public class ClienteServico : IClienteServico
    {
        private static readonly IReadOnlyDictionary<string, Expression<Func<Cliente, object>>> CamposOrdenacao =
            new Dictionary<string, Expression<Func<Cliente, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = c => c.Id,
                ["nome"] = c => c.Nome,
                ["saldo"] = c => c.Saldo,
                ["idade"] = c => c.Idade
            };

        private readonly IClienteRepositorio _clienteRepositorio;

        public ClienteServico(IClienteRepositorio clienteRepositorio)
        {
            _clienteRepositorio = clienteRepositorio;
        }

        public async Task<Result<PagedResult<Cliente>>> Consultar(ClienteFiltro filtro, CancellationToken cancellationToken = default(CancellationToken))
        {
            filtro = filtro ?? new ClienteFiltro();
            var clientes = await _clienteRepositorio.ConsultarTodosCliente(cancellationToken).ConfigureAwait(false);
            var query = clientes ?? Enumerable.Empty<Cliente>();

            if (!string.IsNullOrWhiteSpace(filtro.Nome))
            {
                var nome = filtro.Nome.Trim();
                query = query.Where(c => c.Nome != null && c.Nome.IndexOf(nome, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (filtro.SaldoMin.HasValue)
                query = query.Where(c => c.Saldo >= filtro.SaldoMin.Value);

            if (filtro.SaldoMax.HasValue)
                query = query.Where(c => c.Saldo <= filtro.SaldoMax.Value);

            query = Ordenacao.Aplicar(query, string.IsNullOrWhiteSpace(filtro.Sort) ? "nome" : filtro.Sort, CamposOrdenacao);

            var pagina = PagedResult<Cliente>.Create(query, filtro.Page, filtro.PageSize);
            return Result<PagedResult<Cliente>>.Ok(pagina);
        }

        public async Task<Result<Cliente>> ConsultarPorId(string id, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (string.IsNullOrWhiteSpace(id))
                return Result<Cliente>.Fail(Mensagens.ClienteIdObrigatorio);

            var cliente = await _clienteRepositorio.ConsultarPorId(id.Trim(), cancellationToken).ConfigureAwait(false);
            if (cliente == null)
                return Result<Cliente>.FailNotFound(Mensagens.ClienteNaoEncontrado);

            return Result<Cliente>.Ok(cliente);
        }

        public async Task<Result<Cliente>> AtualizarDados(string id, string nome, string endereco, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (string.IsNullOrWhiteSpace(id))
                return Result<Cliente>.Fail(Mensagens.ClienteIdObrigatorio);

            if (string.IsNullOrWhiteSpace(nome) && string.IsNullOrWhiteSpace(endereco))
                return Result<Cliente>.Fail(Mensagens.DadosClienteObrigatorios);

            var cliente = await _clienteRepositorio.ConsultarPorId(id.Trim(), cancellationToken).ConfigureAwait(false);
            if (cliente == null)
                return Result<Cliente>.FailNotFound(Mensagens.ClienteNaoEncontrado);

            cliente.AtualizarDados(nome, endereco);
            await _clienteRepositorio.Atualizar(cliente, cancellationToken).ConfigureAwait(false);
            return Result<Cliente>.Ok(cliente);
        }

        public async Task<Result<decimal>> ConsultarSaldo(string id, CancellationToken cancellationToken = default(CancellationToken))
        {
            var result = await ConsultarPorId(id, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
            {
                return result.Kind == ResultKind.NotFound
                    ? Result<decimal>.FailNotFound(Mensagens.ClienteNaoEncontrado)
                    : Result<decimal>.Fail(result.Messages);
            }

            return Result<decimal>.Ok(result.Value.Saldo);
        }
    }
}
