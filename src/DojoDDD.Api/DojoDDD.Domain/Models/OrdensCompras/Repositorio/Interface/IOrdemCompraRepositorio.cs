using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain
{
    public interface IOrdemCompraRepositorio
    {
        Task<string> RegistrarOrdemCompra(OrdemCompra ordemCompra, CancellationToken cancellationToken = default(CancellationToken));
        Task<bool> AlterarOrdemCompra(string ordemId, OrdemCompraStatus novoOrdemCompraStatus, CancellationToken cancellationToken = default(CancellationToken));
        Task<OrdemCompra> ConsultarPorId(string id, CancellationToken cancellationToken = default(CancellationToken));
        Task<IEnumerable<OrdemCompra>> ConsultarTodos(CancellationToken cancellationToken = default(CancellationToken));
    }
}
