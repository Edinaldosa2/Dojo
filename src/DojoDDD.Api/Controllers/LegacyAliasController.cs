using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using DojoDDD.Api.DojoDDD.Domain.Models.Produtos;
using DojoDDD.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.Controllers
{
    /// <summary>
    /// Aliases das rotas antigas (sem prefixo /api/v1). Mantidos para não quebrar samples e clientes existentes.
    /// </summary>
    [ApiExplorerSettings(IgnoreApi = true)]
    [ApiController]
    public class LegacyAliasController : Controller
    {
        private readonly IClienteServico _clienteServico;
        private readonly IProdutoServico _produtoServico;
        private readonly IOrdemCompraServico _ordemCompraServico;

        public LegacyAliasController(
            IClienteServico clienteServico,
            IProdutoServico produtoServico,
            IOrdemCompraServico ordemCompraServico)
        {
            _clienteServico = clienteServico;
            _produtoServico = produtoServico;
            _ordemCompraServico = ordemCompraServico;
        }

        [HttpGet("clientes")]
        public async Task<IActionResult> GetClientes([FromQuery] ClienteFiltro filtro, CancellationToken cancellationToken)
        {
            var result = await _clienteServico.Consultar(filtro, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return BadRequest(result.Messages);

            return Ok(result.Value);
        }

        [HttpGet("clientes/{idCliente}")]
        public async Task<IActionResult> GetClienteById(string idCliente, CancellationToken cancellationToken)
        {
            var result = await _clienteServico.ConsultarPorId(idCliente, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return result.Kind == Helpers.ResultKind.NotFound ? NotFound(result.Messages) : (IActionResult)BadRequest(result.Messages);

            return Ok(result.Value);
        }

        [HttpGet("produtos")]
        public async Task<IActionResult> GetProdutos([FromQuery] ProdutoFiltro filtro, CancellationToken cancellationToken)
        {
            var result = await _produtoServico.Consultar(filtro, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return BadRequest(result.Messages);

            return Ok(result.Value);
        }

        [HttpGet("produtos/{id:int}")]
        public async Task<IActionResult> GetProdutoById(int id, CancellationToken cancellationToken)
        {
            var result = await _produtoServico.ConsultarPorId(id, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return result.Kind == Helpers.ResultKind.NotFound ? NotFound(result.Messages) : (IActionResult)BadRequest(result.Messages);

            return Ok(result.Value);
        }

        [HttpGet("ordemcompra/{idOrdemCompra}")]
        public async Task<IActionResult> GetOrdem(string idOrdemCompra, CancellationToken cancellationToken)
        {
            var result = await _ordemCompraServico.ConsultarPorId(idOrdemCompra, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return result.Kind == Helpers.ResultKind.NotFound ? NotFound(result.Messages) : (IActionResult)BadRequest(result.Messages);

            return Ok(result.Value);
        }

        [HttpPost("ordemcompra")]
        public async Task<IActionResult> PostOrdem([FromBody] RegistrarOrdemCompraRequest request, CancellationToken cancellationToken)
        {
            if (request == null)
                return BadRequest(new[] { "Dados da ordem de compra são obrigatórios." });

            var result = await _ordemCompraServico.RegistrarOrdemCompra(
                request.ClienteId,
                request.ProdutoId,
                request.QuantidadeSolicitada,
                null,
                cancellationToken).ConfigureAwait(false);

            if (result.IsFailure)
                return result.Kind == Helpers.ResultKind.NotFound ? NotFound(result.Messages) : (IActionResult)BadRequest(result.Messages);

            return Created("/api/v1/ordens-compra/" + result.Value.Id, result.Value.Id);
        }

        [HttpPatch("ordemcompra/{idOrdemCompra}/analise")]
        public async Task<IActionResult> PatchAnalise(string idOrdemCompra, CancellationToken cancellationToken)
        {
            var result = await _ordemCompraServico
                .AlterarStatusOrdemDeCompraParaEmAnalise(idOrdemCompra, cancellationToken)
                .ConfigureAwait(false);

            if (result.IsFailure)
            {
                if (result.Kind == Helpers.ResultKind.NotFound)
                    return NotFound(result.Messages);
                if (result.Kind == Helpers.ResultKind.Conflict)
                    return Conflict(result.Messages);
                return BadRequest(result.Messages);
            }

            return Ok(result.Value);
        }
    }
}
