using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using DojoDDD.Api.DojoDDD.Domain.Models.Produtos;
using DojoDDD.Api.Helpers;
using DojoDDD.Api.Infrastructure;
using DojoDDD.Api.Models;
using System.Threading.Tasks;
using Xunit;

namespace DojoDDD.Tests
{
    public class ClienteProdutoServicoTests
    {
        [Fact]
        public async Task Clientes_filtra_por_nome_e_saldo()
        {
            var store = DataStore.CreateForTests();
            store.AdicionarCliente(Cliente.Criar("1", "Ana Souza", "Rua 1", 30, 200m));
            store.AdicionarCliente(Cliente.Criar("2", "Bruno Lima", "Rua 2", 40, 800m));
            var sut = new ClienteServico(new ClienteRepositorio(store));

            var result = await sut.Consultar(new ClienteFiltro { Nome = "ana", SaldoMin = 100, PageSize = 20 }).ConfigureAwait(false);

            Assert.True(result.IsSuccess);
            Assert.Equal(1, result.Value.TotalCount);
            Assert.Equal("Ana Souza", result.Value.Items[0].Nome);
        }

        [Fact]
        public async Task PageSize_acima_do_maximo_e_limitado_a_100()
        {
            var store = DataStore.CreateForTests();
            for (var i = 1; i <= 5; i++)
                store.AdicionarCliente(Cliente.Criar(i.ToString(), "Cliente " + i, "Rua", 20, 100m));

            var sut = new ClienteServico(new ClienteRepositorio(store));
            var result = await sut.Consultar(new ClienteFiltro { Page = 1, PageSize = 1000 }).ConfigureAwait(false);

            Assert.Equal(Paginacao.PageSizeMaximo, result.Value.PageSize);
            Assert.Equal(5, result.Value.TotalCount);
        }

        [Fact]
        public async Task Atualizar_nome_nao_altera_saldo()
        {
            var store = DataStore.CreateForTests();
            store.AdicionarCliente(Cliente.Criar("1", "Ana", "Rua 1", 30, 250.55m));
            var sut = new ClienteServico(new ClienteRepositorio(store));

            var result = await sut.AtualizarDados("1", "Ana Clara", "Av. Brasil").ConfigureAwait(false);

            Assert.True(result.IsSuccess);
            Assert.Equal("Ana Clara", result.Value.Nome);
            Assert.Equal("Av. Brasil", result.Value.Endereco);
            Assert.Equal(250.55m, result.Value.Saldo);
        }

        [Fact]
        public async Task Produtos_filtra_por_descricao()
        {
            var store = DataStore.CreateForTests();
            store.AdicionarProduto(Produto.Criar(1, "Cimento CP-II", 10, 50m, 100m));
            store.AdicionarProduto(Produto.Criar(2, "Areia média", 10, 20m, 40m));
            var sut = new ProdutoServico(new ProdutoRepositorio(store));

            var result = await sut.Consultar(new ProdutoFiltro { Descricao = "cimento" }).ConfigureAwait(false);

            Assert.Equal(1, result.Value.TotalCount);
        }

        [Fact]
        public async Task ConsultarPorId_id_invalido_retorna_400_kind()
        {
            var store = DataStore.CreateForTests();
            var sut = new ProdutoServico(new ProdutoRepositorio(store));

            var result = await sut.ConsultarPorId(0).ConfigureAwait(false);

            Assert.Equal(ResultKind.Invalid, result.Kind);
        }
    }
}
