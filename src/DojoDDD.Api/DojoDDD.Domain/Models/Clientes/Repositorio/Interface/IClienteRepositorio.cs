using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Clientes
{
    public interface IClienteRepositorio
    {
        Task<Cliente> ConsultarPorId(string id);
        Task<IEnumerable<Cliente>> ConsultarTodosCliente();
        Task Atualizar(Cliente cliente);
    }
}
