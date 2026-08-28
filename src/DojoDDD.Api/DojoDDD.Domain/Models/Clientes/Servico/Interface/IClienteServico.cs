using DojoDDD.Api.Helpers;
using DojoDDD.Api.Models;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Clientes
{
    public interface IClienteServico
    {
        Task<Result<PagedResult<Cliente>>> Consultar(ClienteFiltro filtro, CancellationToken cancellationToken = default(CancellationToken));
        Task<Result<Cliente>> ConsultarPorId(string id, CancellationToken cancellationToken = default(CancellationToken));
        Task<Result<Cliente>> AtualizarDados(string id, string nome, string endereco, CancellationToken cancellationToken = default(CancellationToken));
        Task<Result<decimal>> ConsultarSaldo(string id, CancellationToken cancellationToken = default(CancellationToken));
    }
}
