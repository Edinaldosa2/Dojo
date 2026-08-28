using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.DojoDDD.Domain.Models.Produtos;
using DojoDDD.Api.Helpers;
using DojoDDD.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.Controllers
{
    /// <summary>Consulta de produtos do catálogo em memória.</summary>
    [Route("api/v1/produtos")]
    public class ProdutoController : ApiControllerBase
    {
        private readonly IProdutoServico _produtoServico;
        private readonly IOrdemCompraServico _ordemCompraServico;

        public ProdutoController(IProdutoServico produtoServico, IOrdemCompraServico ordemCompraServico)
        {
            _produtoServico = produtoServico;
            _ordemCompraServico = ordemCompraServico;
        }

        /// <summary>Lista produtos com filtro por descrição, ordenação e paginação.</summary>
        [HttpGet]
        [HttpHead]
        [ProducesResponseType(typeof(PagedResult<Produto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get([FromQuery] ProdutoFiltro filtro, CancellationToken cancellationToken)
        {
            var result = await _produtoServico.Consultar(filtro, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return FromFailure(result);

            SetPaginationHeaders(result.Value);
            return Ok(result.Value);
        }

        /// <summary>Obtém um produto pelo identificador numérico.</summary>
        [HttpGet("{id}")]
        [HttpHead("{id}")]
        [ProducesResponseType(typeof(Produto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetById([FromRoute] string id, CancellationToken cancellationToken)
        {
            int produtoId;
            if (!int.TryParse(id, out produtoId))
                return BadRequest(CreateProblem(StatusCodes.Status400BadRequest, Result.Fail("Identificador do produto é inválido.")));

            var result = await _produtoServico.ConsultarPorId(produtoId, cancellationToken).ConfigureAwait(false);
            return FromResult(result);
        }

        /// <summary>Lista as ordens de compra que referenciam o produto.</summary>
        [HttpGet("{id}/ordens-compra")]
        [ProducesResponseType(typeof(PagedResult<OrdemCompra>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrdens([FromRoute] string id, [FromQuery] OrdemCompraFiltro filtro, CancellationToken cancellationToken)
        {
            int produtoId;
            if (!int.TryParse(id, out produtoId))
                return BadRequest(CreateProblem(StatusCodes.Status400BadRequest, Result.Fail("Identificador do produto é inválido.")));

            var produto = await _produtoServico.ConsultarPorId(produtoId, cancellationToken).ConfigureAwait(false);
            if (produto.IsFailure)
                return FromFailure(produto);

            filtro = filtro ?? new OrdemCompraFiltro();
            filtro.ProdutoId = produtoId;
            var result = await _ordemCompraServico.Consultar(filtro, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return FromFailure(result);

            SetPaginationHeaders(result.Value);
            return Ok(result.Value);
        }
    }
}
