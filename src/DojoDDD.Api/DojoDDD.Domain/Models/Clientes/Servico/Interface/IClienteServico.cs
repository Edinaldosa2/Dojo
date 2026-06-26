using DojoDDD.Api.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Clientes
{
    public interface IClienteServico
    {
        Task<Result<IEnumerable<Cliente>>> ConsultarTodos();
        Task<Result<Cliente>> ConsultarPorId(string id);
    }
}
