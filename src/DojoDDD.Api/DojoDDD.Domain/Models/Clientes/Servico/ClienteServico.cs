using DojoDDD.Api.Helpers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Clientes
{
    public class ClienteServico : IClienteServico
    {
        private readonly IClienteRepositorio _clienteRepositorio;

        public ClienteServico(IClienteRepositorio clienteRepositorio)
        {
            _clienteRepositorio = clienteRepositorio;
        }

        public async Task<Result<IEnumerable<Cliente>>> ConsultarTodos()
        {
            var clientes = await _clienteRepositorio.ConsultarTodosCliente().ConfigureAwait(false);

            if (clientes == null)
                return Result<IEnumerable<Cliente>>.Fail("Nenhum cliente encontrado.");

            return Result<IEnumerable<Cliente>>.Ok(clientes);
        }

        public async Task<Result<Cliente>> ConsultarPorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return Result<Cliente>.Fail("Identificador do cliente é obrigatório.");

            var cliente = await _clienteRepositorio.ConsultarPorId(id).ConfigureAwait(false);

            if (cliente == null)
                return Result<Cliente>.Fail("Cliente não encontrado.");

            return Result<Cliente>.Ok(cliente);
        }
    }
}
