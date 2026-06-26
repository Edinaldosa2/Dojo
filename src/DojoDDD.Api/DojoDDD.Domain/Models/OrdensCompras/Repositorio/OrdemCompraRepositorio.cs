using DojoDDD.Api.Infrastructure;
using System;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain
{
    public class OrdemCompraRepositorio : IOrdemCompraRepositorio
    {
        private readonly DataStore _dataStore;

        public OrdemCompraRepositorio(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public Task<bool> AlterarOrdemCompra(string ordemId, OrdemCompraStatus novoOrdemCompraStatus)
        {
            lock (_dataStore.SyncRoot)
            {
                var ordemCompra = _dataStore.OrdensCompras.Find(x =>
                    x.Id.Equals(ordemId, StringComparison.InvariantCultureIgnoreCase));

                if (ordemCompra == null)
                    return Task.FromResult(false);

                ordemCompra.Status = novoOrdemCompraStatus;
                return Task.FromResult(true);
            }
        }

        public Task<OrdemCompra> ConsultarPorId(string id)
        {
            lock (_dataStore.SyncRoot)
            {
                var ordemCompra = _dataStore.OrdensCompras.Find(x =>
                    x.Id.Equals(id, StringComparison.InvariantCultureIgnoreCase));

                return Task.FromResult(ordemCompra);
            }
        }

        public Task<string> RegistrarOrdemCompra(OrdemCompra ordemCompra)
        {
            lock (_dataStore.SyncRoot)
            {
                _dataStore.OrdensCompras.Add(ordemCompra);
                return Task.FromResult(ordemCompra.Id);
            }
        }
    }
}
