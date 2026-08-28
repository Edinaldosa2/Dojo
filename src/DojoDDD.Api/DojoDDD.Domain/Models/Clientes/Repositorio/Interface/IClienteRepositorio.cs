using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Clientes
{
    public interface IClienteRepositorio
    {
        Task<Cliente> ConsultarPorId(string id, CancellationToken cancellationToken = default(CancellationToken));
        Task<IEnumerable<Cliente>> ConsultarTodosCliente(CancellationToken cancellationToken = default(CancellationToken));
        Task Atualizar(Cliente cliente, CancellationToken cancellationToken = default(CancellationToken));
    }
}
