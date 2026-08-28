using Bogus;
using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;

namespace DojoDDD.Api.Infrastructure
{
    public class DataStore : IUnidadeDeTrabalho
    {
        private readonly object _syncRoot = new object();

        public object SyncRoot => _syncRoot;

        public DateTime StartedAt { get; } = DateTime.UtcNow;

        public List<OrdemCompra> OrdensCompras { get; } = new List<OrdemCompra>();

        public List<Cliente> Clientes { get; private set; } = new List<Cliente>();

        public List<Produto> Produtos { get; private set; } = new List<Produto>();

        public DataStore(IOptions<SeedOptions> options)
            : this(options != null ? options.Value : SeedOptions.Default)
        {
        }

        public DataStore(SeedOptions options)
        {
            LoadFakeData(options ?? SeedOptions.Default);
        }

        public static DataStore CreateForTests(SeedOptions options = null)
        {
            return new DataStore(options ?? SeedOptions.Vazio);
        }

        public T Executar<T>(Func<T> acao)
        {
            lock (_syncRoot)
            {
                return acao();
            }
        }

        public void Executar(Action acao)
        {
            lock (_syncRoot)
            {
                acao();
            }
        }

        public void AdicionarCliente(Cliente cliente)
        {
            lock (_syncRoot)
            {
                Clientes.Add(cliente);
            }
        }

        public void AdicionarProduto(Produto produto)
        {
            lock (_syncRoot)
            {
                Produtos.Add(produto);
            }
        }

        private void LoadFakeData(SeedOptions options)
        {
            if (options.SkipSeed)
                return;

            Randomizer.Seed = new Random(options.RandomSeed);
            var locale = string.IsNullOrWhiteSpace(options.Locale) ? "pt_BR" : options.Locale;
            var faker = new Faker(locale);

            var clientes = options.Clientes < 0 ? 0 : options.Clientes;
            var produtos = options.Produtos < 0 ? 0 : options.Produtos;

            for (var i = 1; i <= clientes; i++)
            {
                Clientes.Add(Cliente.Criar(
                    id: i.ToString(),
                    nome: faker.Name.FullName(),
                    endereco: faker.Address.FullAddress(),
                    idade: faker.Random.Int(18, 75),
                    saldo: Math.Round(faker.Finance.Amount(500, 5000), 2)));
            }

            for (var i = 1; i <= produtos; i++)
            {
                Produtos.Add(Produto.Criar(
                    id: i,
                    descricao: faker.Commerce.ProductName(),
                    estoque: 1000,
                    precoUnitario: 50m,
                    valorMinimoDeCompra: 500m));
            }
        }
    }
}
