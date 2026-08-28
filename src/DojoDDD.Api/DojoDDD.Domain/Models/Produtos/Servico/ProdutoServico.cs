using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.DojoDDD.Domain.Common;
using DojoDDD.Api.Helpers;
using DojoDDD.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Produtos
{
    public class ProdutoServico : IProdutoServico
    {
        private static readonly IReadOnlyDictionary<string, Expression<Func<Produto, object>>> CamposOrdenacao =
            new Dictionary<string, Expression<Func<Produto, object>>>(StringComparer.OrdinalIgnoreCase)
            {
                ["id"] = p => p.Id,
                ["descricao"] = p => p.Descricao,
                ["estoque"] = p => p.Estoque,
                ["preco"] = p => p.PrecoUnitario,
                ["precounitario"] = p => p.PrecoUnitario
            };

        private readonly IProdutoRepositorio _produtoRepositorio;

        public ProdutoServico(IProdutoRepositorio produtoRepositorio)
        {
            _produtoRepositorio = produtoRepositorio;
        }

        public async Task<Result<PagedResult<Produto>>> Consultar(ProdutoFiltro filtro, CancellationToken cancellationToken = default(CancellationToken))
        {
            filtro = filtro ?? new ProdutoFiltro();
            var produtos = await _produtoRepositorio.Consultar(cancellationToken).ConfigureAwait(false);
            var query = produtos ?? Enumerable.Empty<Produto>();

            if (!string.IsNullOrWhiteSpace(filtro.Descricao))
            {
                var descricao = filtro.Descricao.Trim();
                query = query.Where(p => p.Descricao != null && p.Descricao.IndexOf(descricao, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            query = Ordenacao.Aplicar(query, string.IsNullOrWhiteSpace(filtro.Sort) ? "descricao" : filtro.Sort, CamposOrdenacao);

            var pagina = PagedResult<Produto>.Create(query, filtro.Page, filtro.PageSize);
            return Result<PagedResult<Produto>>.Ok(pagina);
        }

        public async Task<Result<Produto>> ConsultarPorId(int id, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (id <= 0)
                return Result<Produto>.Fail(Mensagens.ProdutoIdInvalido);

            var produto = await _produtoRepositorio.ConsultarPorId(id, cancellationToken).ConfigureAwait(false);
            if (produto == null)
                return Result<Produto>.FailNotFound(Mensagens.ProdutoNaoEncontrado);

            return Result<Produto>.Ok(produto);
        }
    }
}
