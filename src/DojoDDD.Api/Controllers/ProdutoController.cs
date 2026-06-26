using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.DojoDDD.Domain.Models.Produtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DojoDDD.Api.Controllers
{
    [ApiController]
    [Route("produtos")]
    public class ProdutoController : Controller
    {
        private readonly IProdutoServico _produtoServico;

        public ProdutoController(IProdutoServico produtoServico)
        {
            _produtoServico = produtoServico;
        }

        [HttpGet("")]
        [ProducesResponseType(typeof(IEnumerable<Produto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Get()
        {
            var result = await _produtoServico.ConsultarTodos().ConfigureAwait(false);

            if (result.IsFailure)
                return BadRequest(result.Messages);

            return Ok(result.Value);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Produto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetById([FromRoute] string id)
        {
            if (!int.TryParse(id, out var produtoId))
                return BadRequest(new[] { "Identificador do produto é inválido." });

            var result = await _produtoServico.ConsultarPorId(produtoId).ConfigureAwait(false);

            if (result.IsFailure)
            {
                if (result.Messages.Contains("Produto não encontrado."))
                    return NotFound(result.Messages);

                return BadRequest(result.Messages);
            }

            return Ok(result.Value);
        }
    }
}
