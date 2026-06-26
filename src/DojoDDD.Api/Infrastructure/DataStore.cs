using Bogus;
using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using System.Collections.Generic;
using System.Linq;

namespace DojoDDD.Api.Infrastructure
{
    public class DataStore
    {
        private readonly object _syncRoot = new object();

        public object SyncRoot => _syncRoot;

        public List<OrdemCompra> OrdensCompras { get; } = new List<OrdemCompra>();

        public List<Cliente> Clientes { get; private set; }

        public List<Produto> Produtos { get; private set; }

        public DataStore()
        {
            LoadFakeData();
        }

        private void LoadFakeData()
        {
            Clientes = new Faker<Cliente>()
                .RuleFor(s => s.Id, f => f.UniqueIndex.ToString())
                .RuleFor(s => s.Nome, f => f.Name.FullName())
                .RuleFor(s => s.Endereco, f => f.Address.FullAddress())
                .RuleFor(s => s.Saldo, f => f.Finance.Amount(100, 1000))
                .Generate(10)
                .ToList();

            Produtos = new Faker<Produto>()
                .RuleFor(s => s.Id, f => f.UniqueIndex)
                .RuleFor(s => s.Descricao, f => f.Commerce.ProductName())
                .RuleFor(s => s.Estoque, 1000)
                .RuleFor(s => s.ValorMinimoDeCompra, 500)
                .RuleFor(s => s.PrecoUnitario, f => f.Random.Decimal(1, 100))
                .Generate(5)
                .ToList();
        }
    }
}
