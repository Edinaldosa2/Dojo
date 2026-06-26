using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using DojoDDD.Api.Helpers;
using System;
using System.Threading.Tasks;

namespace DojoDDD.Api.DojoDDD.Domain
{
    public class OrdemCompraServico : IOrdemCompraServico
    {
        private readonly IClienteRepositorio _clienteRepositorio;
        private readonly IProdutoRepositorio _produtoRepositorio;
        private readonly IOrdemCompraRepositorio _ordemCompraRepositorio;

        public OrdemCompraServico(
            IClienteRepositorio clienteRepositorio,
            IProdutoRepositorio produtoRepositorio,
            IOrdemCompraRepositorio ordemCompraRepositorio)
        {
            _clienteRepositorio = clienteRepositorio;
            _produtoRepositorio = produtoRepositorio;
            _ordemCompraRepositorio = ordemCompraRepositorio;
        }

        public async Task<Result<string>> RegistrarOrdemCompra(string clienteId, int produtoId, int quantidadeCompra)
        {
            if (string.IsNullOrWhiteSpace(clienteId))
                return Result<string>.Fail("Identificador do cliente é obrigatório.");

            if (produtoId <= 0)
                return Result<string>.Fail("Identificador do produto é inválido.");

            if (quantidadeCompra <= 0)
                return Result<string>.Fail("Quantidade solicitada deve ser maior que zero.");

            var cliente = await _clienteRepositorio.ConsultarPorId(clienteId).ConfigureAwait(false);
            if (cliente == null)
                return Result<string>.Fail("Cliente não encontrado.");

            var produto = await _produtoRepositorio.ConsultarPorId(produtoId).ConfigureAwait(false);
            if (produto == null)
                return Result<string>.Fail("Produto não encontrado.");

            if (quantidadeCompra > produto.Estoque)
                return Result<string>.Fail("Quantidade em estoque não suficiente para compra.");

            var valorOperacao = Math.Round(produto.PrecoUnitario * quantidadeCompra, 2);

            if (valorOperacao < produto.ValorMinimoDeCompra)
                return Result<string>.Fail("Valor mínimo de compra não atendido.");

            if (valorOperacao > cliente.Saldo)
                return Result<string>.Fail("Cliente não possui saldo suficiente para compra.");

            cliente.Saldo -= valorOperacao;
            produto.Estoque -= quantidadeCompra;

            await _clienteRepositorio.Atualizar(cliente).ConfigureAwait(false);
            await _produtoRepositorio.Atualizar(produto).ConfigureAwait(false);

            var novaOrdemDeCompra = new OrdemCompra
            {
                ClienteId = cliente.Id,
                ProdutoId = produto.Id,
                DataOperacao = DateTime.Now,
                PrecoUnitario = produto.PrecoUnitario,
                ValorOperacao = valorOperacao,
                QuantidadeSolicitada = quantidadeCompra
            };

            var ordemId = await _ordemCompraRepositorio.RegistrarOrdemCompra(novaOrdemDeCompra).ConfigureAwait(false);
            return Result<string>.Ok(ordemId);
        }

        public async Task<Result<bool>> AlterarStatusOrdemDeCompraParaEmAnalise(string ordemDeCompraId)
        {
            if (string.IsNullOrWhiteSpace(ordemDeCompraId))
                return Result<bool>.Fail("Identificador da ordem de compra é obrigatório.");

            var ordemDeCompra = await _ordemCompraRepositorio.ConsultarPorId(ordemDeCompraId).ConfigureAwait(false);
            if (ordemDeCompra == null)
                return Result<bool>.Fail("Ordem de compra não encontrada.");

            var alterado = await _ordemCompraRepositorio
                .AlterarOrdemCompra(ordemDeCompraId, OrdemCompraStatus.EmAnalise)
                .ConfigureAwait(false);

            if (!alterado)
                return Result<bool>.Fail("Não foi possível alterar o status da ordem de compra.");

            return Result<bool>.Ok(true);
        }

        public async Task<Result<OrdemCompra>> ConsultarPorId(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return Result<OrdemCompra>.Fail("Identificador da ordem de compra é obrigatório.");

            var ordemCompra = await _ordemCompraRepositorio.ConsultarPorId(id).ConfigureAwait(false);
            if (ordemCompra == null)
                return Result<OrdemCompra>.Fail("Ordem de compra não encontrada.");

            return Result<OrdemCompra>.Ok(ordemCompra);
        }
    }
}
