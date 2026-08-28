using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using DojoDDD.Api.Helpers;
using DojoDDD.Api.Infrastructure;
using Xunit;

namespace DojoDDD.Tests
{
    public class DominioEInfraTests
    {
        [Fact]
        public void Status_helpers_cobrem_transicoes()
        {
            Assert.True(OrdemCompraStatus.Solicitado.PodeAnalisar());
            Assert.False(OrdemCompraStatus.EmAnalise.PodeAnalisar());
            Assert.True(OrdemCompraStatus.EmAnalise.PodeFechar());
            Assert.True(OrdemCompraStatus.Solicitado.PodeCancelar());
            Assert.False(OrdemCompraStatus.Fechado.PodeCancelar());
            Assert.True(OrdemCompraStatus.Fechado.EstaEncerrada());
        }

        [Fact]
        public void Factory_ordem_arredonda_valores()
        {
            var ordem = OrdemCompra.Criar("1", 1, 3, 10.555m, 31.665m);

            Assert.Equal(10.56m, ordem.PrecoUnitario);
            Assert.Equal(31.67m, ordem.ValorOperacao);
            Assert.Equal(OrdemCompraStatus.Solicitado, ordem.Status);
        }

        [Fact]
        public void Seed_reproduzivel_com_mesmo_random_seed()
        {
            var a = new DataStore(new SeedOptions { Locale = "pt_BR", RandomSeed = 42, Clientes = 3, Produtos = 2 });
            var b = new DataStore(new SeedOptions { Locale = "pt_BR", RandomSeed = 42, Clientes = 3, Produtos = 2 });

            Assert.Equal(a.Clientes[0].Nome, b.Clientes[0].Nome);
            Assert.Equal("1", a.Clientes[0].Id);
            Assert.Equal(1, a.Produtos[0].Id);
            Assert.Equal(50m, a.Produtos[0].PrecoUnitario);
        }

        [Fact]
        public void Paginacao_normaliza_limites()
        {
            Assert.Equal(1, Paginacao.NormalizarPage(0));
            Assert.Equal(20, Paginacao.NormalizarPageSize(0));
            Assert.Equal(100, Paginacao.NormalizarPageSize(500));
        }

        [Fact]
        public void IdempotencyStore_e_case_insensitive()
        {
            var store = new IdempotencyStore();
            store.Remember("ABC", "ordem-1");

            string id;
            Assert.True(store.TryGet("abc", out id));
            Assert.Equal("ordem-1", id);
        }

        [Fact]
        public void Cliente_id_compare_ignora_caixa()
        {
            var store = DataStore.CreateForTests();
            store.AdicionarCliente(Cliente.Criar("AbC", "Ana", "Rua", 20, 10m));
            var repo = new ClienteRepositorio(store);

            var encontrado = repo.ConsultarPorId("abc").GetAwaiter().GetResult();

            Assert.NotNull(encontrado);
            Assert.Equal("AbC", encontrado.Id);
        }
    }
}
