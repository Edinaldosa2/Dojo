using DojoDDD.Api.Infrastructure;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain
{
    public class ProdutoRepositorio : IProdutoRepositorio
    {
        private readonly DataStore _dataStore;

        public ProdutoRepositorio(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        public Task<IEnumerable<Produto>> Consultar(CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_dataStore.SyncRoot)
            {
                return Task.FromResult<IEnumerable<Produto>>(_dataStore.Produtos.ToList());
            }
        }

        public Task<Produto> ConsultarPorId(int id, CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_dataStore.SyncRoot)
            {
                var produto = _dataStore.Produtos.Find(x => x.Id == id);
                return Task.FromResult(produto);
            }
        }

        public Task Atualizar(Produto produto, CancellationToken cancellationToken = default(CancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            lock (_dataStore.SyncRoot)
            {
                var index = _dataStore.Produtos.FindIndex(x => produto != null && x.Id == produto.Id);
                if (index >= 0)
                    _dataStore.Produtos[index] = produto;
            }

            return Task.CompletedTask;
        }
    }
}
