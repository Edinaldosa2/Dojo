using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.Helpers;
using DojoDDD.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.Controllers
{
    /// <summary>Ciclo de vida da ordem de compra: registro, análise, fechamento e cancelamento.</summary>
    [Route("api/v1/ordens-compra")]
    public class OrdemCompraController : ApiControllerBase
    {
        public const string IdempotencyHeader = "Idempotency-Key";

        private readonly IOrdemCompraServico _ordemCompraServico;

        public OrdemCompraController(IOrdemCompraServico ordemCompraServico)
        {
            _ordemCompraServico = ordemCompraServico;
        }

        /// <summary>Lista ordens de compra com filtro por cliente, produto e status.</summary>
        [HttpGet]
        [HttpHead]
        [ProducesResponseType(typeof(PagedResult<OrdemCompra>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get([FromQuery] OrdemCompraFiltro filtro, CancellationToken cancellationToken)
        {
            var result = await _ordemCompraServico.Consultar(filtro, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return FromFailure(result);

            SetPaginationHeaders(result.Value);
            return Ok(result.Value);
        }

        /// <summary>Obtém uma ordem de compra pelo identificador.</summary>
        [HttpGet("{idOrdemCompra}")]
        [HttpHead("{idOrdemCompra}")]
        [ProducesResponseType(typeof(OrdemCompra), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetById([FromRoute] string idOrdemCompra, CancellationToken cancellationToken)
        {
            var result = await _ordemCompraServico.ConsultarPorId(idOrdemCompra, cancellationToken).ConfigureAwait(false);
            return FromResult(result);
        }

        /// <summary>Registra uma ordem de compra. Envie Idempotency-Key para repetir o POST com segurança.</summary>
        [HttpPost]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(string), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Post([FromBody] RegistrarOrdemCompraRequest request, CancellationToken cancellationToken)
        {
            if (request == null)
                return BadRequest(CreateProblem(StatusCodes.Status400BadRequest, Result.Fail("Dados da ordem de compra são obrigatórios.")));

            string idempotencyKey = null;
            if (Request.Headers.ContainsKey(IdempotencyHeader))
                idempotencyKey = Request.Headers[IdempotencyHeader].ToString();

            var result = await _ordemCompraServico.RegistrarOrdemCompra(
                request.ClienteId != null ? request.ClienteId.Trim() : request.ClienteId,
                request.ProdutoId,
                request.QuantidadeSolicitada,
                idempotencyKey,
                cancellationToken).ConfigureAwait(false);

            if (result.IsFailure)
                return FromFailure(result);

            var location = "/api/v1/ordens-compra/" + result.Value.Id;
            Response.Headers["Location"] = location;

            if (result.Value.Idempotente)
                return Ok(result.Value.Id);

            return Created(location, result.Value.Id);
        }

        /// <summary>Move a ordem de Solicitado para EmAnalise.</summary>
        [HttpPatch("{idOrdemCompra}/analise")]
        [ProducesResponseType(typeof(OrdemCompra), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> PatchEmAnalise([FromRoute] string idOrdemCompra, CancellationToken cancellationToken)
        {
            var result = await _ordemCompraServico
                .AlterarStatusOrdemDeCompraParaEmAnalise(idOrdemCompra, cancellationToken)
                .ConfigureAwait(false);

            return FromResult(result);
        }

        /// <summary>Fecha a ordem. Somente a partir de EmAnalise.</summary>
        [HttpPatch("{idOrdemCompra}/fechar")]
        [ProducesResponseType(typeof(OrdemCompra), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PatchFechar([FromRoute] string idOrdemCompra, CancellationToken cancellationToken)
        {
            var result = await _ordemCompraServico.Fechar(idOrdemCompra, cancellationToken).ConfigureAwait(false);
            return FromResult(result);
        }

        /// <summary>Cancela a ordem (Solicitado ou EmAnalise) e devolve estoque e saldo.</summary>
        [HttpPatch("{idOrdemCompra}/cancelar")]
        [ProducesResponseType(typeof(OrdemCompra), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> PatchCancelar([FromRoute] string idOrdemCompra, CancellationToken cancellationToken)
        {
            var result = await _ordemCompraServico.Cancelar(idOrdemCompra, cancellationToken).ConfigureAwait(false);
            return FromResult(result);
        }
    }
}
