using DojoDDD.Api.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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

        public Task<bool> AlterarOrdemCompra(string ordemId, OrdemCompraStatus novoOrdemCompraStatus, CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_dataStore.SyncRoot)
            {
                var ordemCompra = FindLocked(ordemId);
                if (ordemCompra == null)
                    return Task.FromResult(false);

                switch (novoOrdemCompraStatus)
                {
                    case OrdemCompraStatus.EmAnalise:
                        ordemCompra.MarcarEmAnalise();
                        break;
                    case OrdemCompraStatus.Fechado:
                        ordemCompra.Fechar();
                        break;
                    case OrdemCompraStatus.Cancelado:
                        ordemCompra.Cancelar();
                        break;
                    default:
                        return Task.FromResult(false);
                }

                return Task.FromResult(true);
            }
        }

        public Task<OrdemCompra> ConsultarPorId(string id, CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_dataStore.SyncRoot)
            {
                return Task.FromResult(FindLocked(id));
            }
        }

        public Task<IEnumerable<OrdemCompra>> ConsultarTodos(CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_dataStore.SyncRoot)
            {
                return Task.FromResult<IEnumerable<OrdemCompra>>(_dataStore.OrdensCompras.ToList());
            }
        }

        public Task<string> RegistrarOrdemCompra(OrdemCompra ordemCompra, CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_dataStore.SyncRoot)
            {
                _dataStore.OrdensCompras.Add(ordemCompra);
                return Task.FromResult(ordemCompra.Id);
            }
        }

        private OrdemCompra FindLocked(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return null;

            var trimmed = id.Trim();
            return _dataStore.OrdensCompras.Find(x =>
                x.Id != null && x.Id.Equals(trimmed, StringComparison.InvariantCultureIgnoreCase));
        }
    }
}
