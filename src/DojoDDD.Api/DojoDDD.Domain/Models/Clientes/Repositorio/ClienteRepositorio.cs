using DojoDDD.Api.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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

        public Task<Cliente> ConsultarPorId(string id, CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_dataStore.SyncRoot)
            {
                var cliente = _dataStore.Clientes.Find(x =>
                    x.Id != null && x.Id.Equals(id, StringComparison.InvariantCultureIgnoreCase));

                return Task.FromResult(cliente);
            }
        }

        public Task<IEnumerable<Cliente>> ConsultarTodosCliente(CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_dataStore.SyncRoot)
            {
                return Task.FromResult<IEnumerable<Cliente>>(_dataStore.Clientes.ToList());
            }
        }

        public Task Atualizar(Cliente cliente, CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_dataStore.SyncRoot)
            {
                var index = _dataStore.Clientes.FindIndex(x =>
                    x.Id != null && cliente != null && x.Id.Equals(cliente.Id, StringComparison.InvariantCultureIgnoreCase));

                if (index >= 0)
                    _dataStore.Clientes[index] = cliente;
            }

            return Task.CompletedTask;
        }
    }
}
