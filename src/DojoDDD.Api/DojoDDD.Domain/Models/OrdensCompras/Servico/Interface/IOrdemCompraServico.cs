using DojoDDD.Api.Helpers;
using DojoDDD.Api.Models;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain
{
    public interface IOrdemCompraServico
    {
        Task<Result<OrdemCompra>> ConsultarPorId(string id, CancellationToken cancellationToken = default(CancellationToken));
        Task<Result<PagedResult<OrdemCompra>>> Consultar(OrdemCompraFiltro filtro, CancellationToken cancellationToken = default(CancellationToken));
        Task<Result<OrdemCompra>> AlterarStatusOrdemDeCompraParaEmAnalise(string ordemDeCompraId, CancellationToken cancellationToken = default(CancellationToken));
        Task<Result<OrdemCompra>> Fechar(string ordemDeCompraId, CancellationToken cancellationToken = default(CancellationToken));
        Task<Result<OrdemCompra>> Cancelar(string ordemDeCompraId, CancellationToken cancellationToken = default(CancellationToken));
        Task<Result<OrdemCompraRegistro>> RegistrarOrdemCompra(string clienteId, int produtoId, int quantidadeCompra, string idempotencyKey, CancellationToken cancellationToken = default(CancellationToken));
    }
}
