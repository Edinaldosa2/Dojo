using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using DojoDDD.Api.Infrastructure;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Clientes
{
    public class ClienteRepositorio : IClienteRepositorio
    {
        private readonly DataStore _dataStore;

        public ClienteRepositorio(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public Task<Cliente> ConsultarPorId(string id)
        {
            lock (_dataStore.SyncRoot)
            {
                var cliente = _dataStore.Clientes.Find(x => x.Id == id);
                return Task.FromResult(cliente);
            }
        }

        public Task<IEnumerable<Cliente>> ConsultarTodosCliente()
        {
            lock (_dataStore.SyncRoot)
            {
                return Task.FromResult<IEnumerable<Cliente>>(_dataStore.Clientes.ToList());
            }
        }

        public Task Atualizar(Cliente cliente)
        {
            lock (_dataStore.SyncRoot)
            {
                var index = _dataStore.Clientes.FindIndex(x => x.Id == cliente.Id);
                if (index >= 0)
                    _dataStore.Clientes[index] = cliente;
            }

            return Task.CompletedTask;
        }
    }
}
