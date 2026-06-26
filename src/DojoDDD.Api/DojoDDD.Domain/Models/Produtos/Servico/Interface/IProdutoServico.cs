using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Produtos
{
    public interface IProdutoServico
    {
        Task<Result<IEnumerable<Produto>>> ConsultarTodos();
        Task<Result<Produto>> ConsultarPorId(int id);
    }
}
