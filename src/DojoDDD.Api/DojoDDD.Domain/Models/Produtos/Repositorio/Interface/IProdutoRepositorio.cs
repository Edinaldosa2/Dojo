using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain
{
    public interface IProdutoRepositorio
    {
        Task<Produto> ConsultarPorId(int id, CancellationToken cancellationToken = default(CancellationToken));
        Task<IEnumerable<Produto>> Consultar(CancellationToken cancellationToken = default(CancellationToken));
        Task Atualizar(Produto produto, CancellationToken cancellationToken = default(CancellationToken));
    }
}
