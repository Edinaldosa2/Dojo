using DojoDDD.Api.DojoDDD.Domain.Common;
using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using DojoDDD.Api.Helpers;
using DojoDDD.Api.Infrastructure;
using DojoDDD.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain
{
    public class OrdemCompraServico : IOrdemCompraServico
    {
        private static readonly IReadOnlyDictionary<string, Expression<Func<OrdemCompra, object>>> CamposOrdenacao =
            new Dictionary<string, Expression<Func<OrdemCompra, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = o => o.Id,
                ["data"] = o => o.DataOperacao,
                ["dataoperacao"] = o => o.DataOperacao,
                ["status"] = o => o.Status,
                ["valor"] = o => o.ValorOperacao,
                ["valoroperacao"] = o => o.ValorOperacao,
                ["clienteid"] = o => o.ClienteId,
                ["produtoid"] = o => o.ProdutoId
            };

        private readonly IClienteRepositorio _clienteRepositorio;
        private readonly IProdutoRepositorio _produtoRepositorio;
        private readonly IOrdemCompraRepositorio _ordemCompraRepositorio;
        private readonly IUnidadeDeTrabalho _unidadeDeTrabalho;
        private readonly IdempotencyStore _idempotencyStore;

        public OrdemCompraServico(
            IClienteRepositorio clienteRepositorio,
            IProdutoRepositorio produtoRepositorio,
            IOrdemCompraRepositorio ordemCompraRepositorio,
            IUnidadeDeTrabalho unidadeDeTrabalho,
            IdempotencyStore idempotencyStore)
        {
            _clienteRepositorio = clienteRepositorio;
            _produtoRepositorio = produtoRepositorio;
            _ordemCompraRepositorio = ordemCompraRepositorio;
            _unidadeDeTrabalho = unidadeDeTrabalho;
            _idempotencyStore = idempotencyStore;
        }

        public Task<Result<OrdemCompraRegistro>> RegistrarOrdemCompra(
            string clienteId,
            int produtoId,
            int quantidadeCompra,
            string idempotencyKey,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(clienteId))
                return Task.FromResult(Result<OrdemCompraRegistro>.Fail(Mensagens.ClienteIdObrigatorio));

            if (produtoId <= 0)
                return Task.FromResult(Result<OrdemCompraRegistro>.Fail(Mensagens.ProdutoIdInvalido));

            if (quantidadeCompra <= 0)
                return Task.FromResult(Result<OrdemCompraRegistro>.Fail(Mensagens.QuantidadeInvalida));

            var chave = string.IsNullOrWhiteSpace(idempotencyKey) ? null : idempotencyKey.Trim();

            var resultado = _unidadeDeTrabalho.Executar(() =>
            {
                if (chave != null)
                {
                    string existente;
                    if (_idempotencyStore.TryGet(chave, out existente))
                    {
                        return Result<OrdemCompraRegistro>.Ok(new OrdemCompraRegistro
                        {
                            Id = existente,
                            Idempotente = true
                        });
                    }
                }

                return RegistrarAtomico(clienteId.Trim(), produtoId, quantidadeCompra, chave, cancellationToken);
            });

            return Task.FromResult(resultado);
        }

        public async Task<Result<OrdemCompra>> AlterarStatusOrdemDeCompraParaEmAnalise(string ordemDeCompraId, CancellationToken cancellationToken = default(CancellationToken))
        {
            return await AlterarStatus(ordemDeCompraId, OrdemCompraStatus.EmAnalise, cancellationToken).ConfigureAwait(false);
        }

        public async Task<Result<OrdemCompra>> Fechar(string ordemDeCompraId, CancellationToken cancellationToken = default(CancellationToken))
        {
            return await AlterarStatus(ordemDeCompraId, OrdemCompraStatus.Fechado, cancellationToken).ConfigureAwait(false);
        }

        public Task<Result<OrdemCompra>> Cancelar(string ordemDeCompraId, CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(ordemDeCompraId))
                return Task.FromResult(Result<OrdemCompra>.Fail(Mensagens.OrdemIdObrigatorio));

            var resultado = _unidadeDeTrabalho.Executar(() =>
                CancelarAtomico(ordemDeCompraId.Trim(), cancellationToken));

            return Task.FromResult(resultado);
        }

        public async Task<Result<OrdemCompra>> ConsultarPorId(string id, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (string.IsNullOrWhiteSpace(id))
                return Result<OrdemCompra>.Fail(Mensagens.OrdemIdObrigatorio);

            var ordemCompra = await _ordemCompraRepositorio.ConsultarPorId(id.Trim(), cancellationToken).ConfigureAwait(false);
            if (ordemCompra == null)
                return Result<OrdemCompra>.FailNotFound(Mensagens.OrdemNaoEncontrada);

            return Result<OrdemCompra>.Ok(ordemCompra);
        }

        public async Task<Result<PagedResult<OrdemCompra>>> Consultar(OrdemCompraFiltro filtro, CancellationToken cancellationToken = default(CancellationToken))
        {
            filtro = filtro ?? new OrdemCompraFiltro();
            var ordens = await _ordemCompraRepositorio.ConsultarTodos(cancellationToken).ConfigureAwait(false);
            var query = ordens ?? Enumerable.Empty<OrdemCompra>();

            if (!string.IsNullOrWhiteSpace(filtro.ClienteId))
            {
                var clienteId = filtro.ClienteId.Trim();
                query = query.Where(o => o.ClienteId != null && o.ClienteId.Equals(clienteId, StringComparison.InvariantCultureIgnoreCase));
            }

            if (filtro.ProdutoId.HasValue)
                query = query.Where(o => o.ProdutoId == filtro.ProdutoId.Value);

            if (filtro.Status.HasValue)
                query = query.Where(o => o.Status == filtro.Status.Value);

            query = Ordenacao.Aplicar(query, string.IsNullOrWhiteSpace(filtro.Sort) ? "-data" : filtro.Sort, CamposOrdenacao);

            var pagina = PagedResult<OrdemCompra>.Create(query, filtro.Page, filtro.PageSize);
            return Result<PagedResult<OrdemCompra>>.Ok(pagina);
        }

        private Result<OrdemCompraRegistro> RegistrarAtomico(string clienteId, int produtoId, int quantidadeCompra, string chave, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var cliente = _clienteRepositorio.ConsultarPorId(clienteId, cancellationToken).GetAwaiter().GetResult();
            if (cliente == null)
                return Result<OrdemCompraRegistro>.FailNotFound(Mensagens.ClienteNaoEncontrado);

            var produto = _produtoRepositorio.ConsultarPorId(produtoId, cancellationToken).GetAwaiter().GetResult();
            if (produto == null)
                return Result<OrdemCompraRegistro>.FailNotFound(Mensagens.ProdutoNaoEncontrado);

            if (!produto.PossuiEstoque(quantidadeCompra))
                return Result<OrdemCompraRegistro>.Fail(Mensagens.EstoqueInsuficiente);

            if (!produto.AtendeValorMinimo(quantidadeCompra))
                return Result<OrdemCompraRegistro>.Fail(Mensagens.ValorMinimoNaoAtendido);

            var valorOperacao = produto.CalcularValorOperacao(quantidadeCompra);
            if (!cliente.PossuiSaldo(valorOperacao))
                return Result<OrdemCompraRegistro>.Fail(Mensagens.SaldoInsuficiente);

            cliente.DebitarSaldo(valorOperacao);
            produto.DebitarEstoque(quantidadeCompra);

            _clienteRepositorio.Atualizar(cliente, cancellationToken).GetAwaiter().GetResult();
            _produtoRepositorio.Atualizar(produto, cancellationToken).GetAwaiter().GetResult();

            var novaOrdem = OrdemCompra.Criar(cliente.Id, produto.Id, quantidadeCompra, produto.PrecoUnitario, valorOperacao);
            var ordemId = _ordemCompraRepositorio.RegistrarOrdemCompra(novaOrdem, cancellationToken).GetAwaiter().GetResult();

            if (chave != null)
                _idempotencyStore.Remember(chave, ordemId);

            return Result<OrdemCompraRegistro>.Ok(new OrdemCompraRegistro { Id = ordemId, Idempotente = false });
        }

        private Result<OrdemCompra> CancelarAtomico(string ordemId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var ordem = _ordemCompraRepositorio.ConsultarPorId(ordemId, cancellationToken).GetAwaiter().GetResult();
            if (ordem == null)
                return Result<OrdemCompra>.FailNotFound(Mensagens.OrdemNaoEncontrada);

            if (!ordem.PodeCancelar())
                return Result<OrdemCompra>.FailConflict(Mensagens.StatusInvalidoParaCancelar);

            var cliente = _clienteRepositorio.ConsultarPorId(ordem.ClienteId, cancellationToken).GetAwaiter().GetResult();
            var produto = _produtoRepositorio.ConsultarPorId(ordem.ProdutoId, cancellationToken).GetAwaiter().GetResult();

            if (cliente != null)
            {
                cliente.CreditarSaldo(ordem.ValorOperacao);
                _clienteRepositorio.Atualizar(cliente, cancellationToken).GetAwaiter().GetResult();
            }

            if (produto != null)
            {
                produto.RestaurarEstoque(ordem.QuantidadeSolicitada);
                _produtoRepositorio.Atualizar(produto, cancellationToken).GetAwaiter().GetResult();
            }

            ordem.Cancelar();
            return Result<OrdemCompra>.Ok(ordem);
        }

        private Task<Result<OrdemCompra>> AlterarStatus(string ordemDeCompraId, OrdemCompraStatus novoStatus, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(ordemDeCompraId))
                return Task.FromResult(Result<OrdemCompra>.Fail(Mensagens.OrdemIdObrigatorio));

            var resultado = _unidadeDeTrabalho.Executar(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                var id = ordemDeCompraId.Trim();
                var ordemDeCompra = _ordemCompraRepositorio.ConsultarPorId(id, cancellationToken).GetAwaiter().GetResult();
                if (ordemDeCompra == null)
                    return Result<OrdemCompra>.FailNotFound(Mensagens.OrdemNaoEncontrada);

                if (novoStatus == OrdemCompraStatus.EmAnalise && !ordemDeCompra.PodeAnalisar())
                    return Result<OrdemCompra>.FailConflict(Mensagens.StatusInvalidoParaAnalise);

                if (novoStatus == OrdemCompraStatus.Fechado && !ordemDeCompra.PodeFechar())
                    return Result<OrdemCompra>.FailConflict(Mensagens.StatusInvalidoParaFechar);

                if (novoStatus == OrdemCompraStatus.EmAnalise)
                    ordemDeCompra.MarcarEmAnalise();
                else if (novoStatus == OrdemCompraStatus.Fechado)
                    ordemDeCompra.Fechar();
                else
                    return Result<OrdemCompra>.Fail(Mensagens.FalhaAlterarStatus);

                return Result<OrdemCompra>.Ok(ordemDeCompra);
            });

            return Task.FromResult(resultado);
        }
    }
}
