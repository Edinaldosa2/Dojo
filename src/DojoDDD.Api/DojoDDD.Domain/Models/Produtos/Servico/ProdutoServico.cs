using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Produtos
{
    public class ProdutoServico : IProdutoServico
    {
        private readonly IProdutoRepositorio _produtoRepositorio;

        public ProdutoServico(IProdutoRepositorio produtoRepositorio)
        {
            _produtoRepositorio = produtoRepositorio;
        }

        public async Task<Result<IEnumerable<Produto>>> ConsultarTodos()
        {
            var produtos = await _produtoRepositorio.Consultar().ConfigureAwait(false);

            if (produtos == null)
                return Result<IEnumerable<Produto>>.Fail("Nenhum produto encontrado.");

            return Result<IEnumerable<Produto>>.Ok(produtos);
        }

        public async Task<Result<Produto>> ConsultarPorId(int id)
        {
            if (id <= 0)
                return Result<Produto>.Fail("Identificador do produto é inválido.");

            var produto = await _produtoRepositorio.ConsultarPorId(id).ConfigureAwait(false);

            if (produto == null)
                return Result<Produto>.Fail("Produto não encontrado.");

            return Result<Produto>.Ok(produto);
        }
    }
}
