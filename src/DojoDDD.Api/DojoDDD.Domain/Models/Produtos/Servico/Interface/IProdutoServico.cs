using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.Helpers;
using DojoDDD.Api.Models;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Produtos
{
    public interface IProdutoServico
    {
        Task<Result<PagedResult<Produto>>> Consultar(ProdutoFiltro filtro, CancellationToken cancellationToken = default(CancellationToken));
        Task<Result<Produto>> ConsultarPorId(int id, CancellationToken cancellationToken = default(CancellationToken));
    }
}
