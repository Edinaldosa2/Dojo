using DojoDDD.Api.Helpers;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain
{
    public interface IOrdemCompraServico
    {
        Task<Result<OrdemCompra>> ConsultarPorId(string id);
        Task<Result<bool>> AlterarStatusOrdemDeCompraParaEmAnalise(string ordemDeCompraId);
        Task<Result<string>> RegistrarOrdemCompra(string clienteId, int produtoId, int quantidadeCompra);
    }
}
