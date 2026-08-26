using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DojoDDD.Api.Controllers
{
    [ApiController]
    [Route("ordemcompra")]
    public class OrdemCompraController : Controller
    {
        private readonly IOrdemCompraServico _ordemCompraServico;

        public OrdemCompraController(IOrdemCompraServico ordemCompraServico)
        {
            _ordemCompraServico = ordemCompraServico;
        }

        [HttpGet("{idOrdemCompra}", Name = "GetOrdemCompraById")]
        [ProducesResponseType(typeof(OrdemCompra), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetById([FromRoute] string idOrdemCompra)
        {
            var result = await _ordemCompraServico.ConsultarPorId(idOrdemCompra).ConfigureAwait(false);

            if (result.IsFailure)
            {
                if (result.Messages.Contains("Ordem de compra não encontrada."))
                    return NotFound(result.Messages);

                return BadRequest(result.Messages);
            }

            return Ok(result.Value);
        }

        [HttpPost]
        [ProducesResponseType(typeof(string), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Post([FromBody] RegistrarOrdemCompraRequest request)
        {
            if (request == null)
                return BadRequest(new[] { "Dados da ordem de compra são obrigatórios." });

            var result = await _ordemCompraServico.RegistrarOrdemCompra(
                request.ClienteId,
                request.ProdutoId,
                request.QuantidadeSolicitada).ConfigureAwait(false);

            if (result.IsFailure)
                return BadRequest(result.Messages);

            return CreatedAtRoute(
                routeName: "GetOrdemCompraById",
                routeValues: new { idOrdemCompra = result.Value },
                value: result.Value);
        }

        [HttpPatch("{idOrdemCompra}/analise")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PatchEmAnalise([FromRoute] string idOrdemCompra)
        {
            var result = await _ordemCompraServico
                .AlterarStatusOrdemDeCompraParaEmAnalise(idOrdemCompra)
                .ConfigureAwait(false);

            if (result.IsFailure)
            {
                if (result.Messages.Contains("Ordem de compra não encontrada."))
                    return NotFound(result.Messages);

                return BadRequest(result.Messages);
            }

            return Ok(result.Value);
        }
    }
}
