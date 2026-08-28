using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using DojoDDD.Api.Helpers;
using DojoDDD.Api.Infrastructure;
using DojoDDD.Api.Models;
using System.Threading.Tasks;
using Xunit;

namespace DojoDDD.Tests
{
    public class OrdemCompraServicoTests
    {
        [Fact]
        public async Task Registrar_quando_valido_desconta_saldo_e_estoque()
        {
            var sut = CreateSut(out var store, ClienteRico(), ProdutoPadrao());

            var result = await sut.RegistrarOrdemCompra("1", 1, 10, null).ConfigureAwait(false);

            Assert.True(result.IsSuccess);
            Assert.False(result.Value.Idempotente);
            Assert.Equal(500m, store.Clientes[0].Saldo);
            Assert.Equal(990m, store.Produtos[0].Estoque);
            Assert.Single(store.OrdensCompras);
            Assert.Equal(OrdemCompraStatus.Solicitado, store.OrdensCompras[0].Status);
        }

        [Fact]
        public async Task Registrar_rejeita_quantidade_zero()
        {
            var sut = CreateSut(out _, ClienteRico(), ProdutoPadrao());

            var result = await sut.RegistrarOrdemCompra("1", 1, 0, null).ConfigureAwait(false);

            Assert.True(result.IsFailure);
            Assert.Equal(ResultKind.Invalid, result.Kind);
        }

        [Fact]
        public async Task Registrar_rejeita_estoque_insuficiente()
        {
            var sut = CreateSut(out _, ClienteRico(), Produto.Criar(1, "Cimento", 2, 50m, 50m));

            var result = await sut.RegistrarOrdemCompra("1", 1, 10, null).ConfigureAwait(false);

            Assert.True(result.IsFailure);
            Assert.Contains("estoque", string.Join(" ", result.Messages).ToLowerInvariant());
        }

        [Fact]
        public async Task Registrar_rejeita_valor_minimo()
        {
            var sut = CreateSut(out _, ClienteRico(), ProdutoPadrao());

            var result = await sut.RegistrarOrdemCompra("1", 1, 1, null).ConfigureAwait(false);

            Assert.True(result.IsFailure);
        }

        [Fact]
        public async Task Registrar_rejeita_saldo_insuficiente()
        {
            var sut = CreateSut(out _, Cliente.Criar("1", "Ana", "Rua 1", 30, 100m), ProdutoPadrao());

            var result = await sut.RegistrarOrdemCompra("1", 1, 10, null).ConfigureAwait(false);

            Assert.True(result.IsFailure);
        }

        [Fact]
        public async Task Registrar_cliente_inexistente_retorna_not_found()
        {
            var sut = CreateSut(out _, null, ProdutoPadrao());

            var result = await sut.RegistrarOrdemCompra("99", 1, 10, null).ConfigureAwait(false);

            Assert.Equal(ResultKind.NotFound, result.Kind);
        }

        [Fact]
        public async Task Analise_fecha_e_cancela_respeitam_transicoes()
        {
            var sut = CreateSut(out _, ClienteRico(), ProdutoPadrao());
            var criado = await sut.RegistrarOrdemCompra("1", 1, 10, null).ConfigureAwait(false);
            var id = criado.Value.Id;

            var analise = await sut.AlterarStatusOrdemDeCompraParaEmAnalise(id).ConfigureAwait(false);
            Assert.True(analise.IsSuccess);
            Assert.Equal(OrdemCompraStatus.EmAnalise, analise.Value.Status);

            var fecharCedo = await sut.Fechar(id).ConfigureAwait(false);
            Assert.True(fecharCedo.IsSuccess);

            var cancelarFechado = await sut.Cancelar(id).ConfigureAwait(false);
            Assert.Equal(ResultKind.Conflict, cancelarFechado.Kind);
        }

        [Fact]
        public async Task Fechar_somente_a_partir_de_em_analise()
        {
            var sut = CreateSut(out _, ClienteRico(), ProdutoPadrao());
            var criado = await sut.RegistrarOrdemCompra("1", 1, 10, null).ConfigureAwait(false);

            var fechar = await sut.Fechar(criado.Value.Id).ConfigureAwait(false);

            Assert.Equal(ResultKind.Conflict, fechar.Kind);
        }

        [Fact]
        public async Task Cancelar_restaura_estoque_e_saldo()
        {
            var sut = CreateSut(out var store, ClienteRico(), ProdutoPadrao());
            var criado = await sut.RegistrarOrdemCompra("1", 1, 10, null).ConfigureAwait(false);

            var cancelado = await sut.Cancelar(criado.Value.Id).ConfigureAwait(false);

            Assert.True(cancelado.IsSuccess);
            Assert.Equal(OrdemCompraStatus.Cancelado, cancelado.Value.Status);
            Assert.Equal(1000m, store.Clientes[0].Saldo);
            Assert.Equal(1000m, store.Produtos[0].Estoque);
        }

        [Fact]
        public async Task Idempotency_key_repete_a_mesma_ordem()
        {
            var sut = CreateSut(out var store, ClienteRico(), ProdutoPadrao());

            var primeiro = await sut.RegistrarOrdemCompra("1", 1, 10, "pedido-1").ConfigureAwait(false);
            var segundo = await sut.RegistrarOrdemCompra("1", 1, 10, "pedido-1").ConfigureAwait(false);

            Assert.True(segundo.Value.Idempotente);
            Assert.Equal(primeiro.Value.Id, segundo.Value.Id);
            Assert.Single(store.OrdensCompras);
        }

        [Fact]
        public async Task Consultar_filtra_por_cliente_e_pagina()
        {
            var sut = CreateSut(out _, ClienteRico(), ProdutoPadrao());
            await sut.RegistrarOrdemCompra("1", 1, 10, null).ConfigureAwait(false);

            var lista = await sut.Consultar(new OrdemCompraFiltro { ClienteId = "1", Page = 1, PageSize = 10 }).ConfigureAwait(false);

            Assert.True(lista.IsSuccess);
            Assert.Equal(1, lista.Value.TotalCount);
        }

        private static OrdemCompraServico CreateSut(out DataStore store, Cliente cliente, Produto produto)
        {
            store = DataStore.CreateForTests();
            if (cliente != null)
                store.AdicionarCliente(cliente);
            if (produto != null)
                store.AdicionarProduto(produto);

            return new OrdemCompraServico(
                new ClienteRepositorio(store),
                new ProdutoRepositorio(store),
                new OrdemCompraRepositorio(store),
                store,
                new IdempotencyStore());
        }

        private static Cliente ClienteRico() => Cliente.Criar("1", "Ana Silva", "Rua A, 100", 32, 1000m);

        private static Produto ProdutoPadrao() => Produto.Criar(1, "Cimento", 1000m, 50m, 500m);
    }
}
