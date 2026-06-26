using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DojoDDD.Api.Controllers
{
    [ApiController]
    [Route("clientes")]
    public class ClienteController : Controller
    {
        private readonly IClienteServico _clienteServico;

        public ClienteController(IClienteServico clienteServico)
        {
            _clienteServico = clienteServico;
        }

        [HttpGet("")]
        [Produces("application/json", Type = typeof(IEnumerable<Cliente>))]
        [ProducesResponseType(typeof(IEnumerable<Cliente>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Get()
        {
            var result = await _clienteServico.ConsultarTodos().ConfigureAwait(false);

            if (result.IsFailure)
                return BadRequest(result.Messages);

            return Ok(result.Value);
        }

        [HttpGet("{idCliente}")]
        [ProducesResponseType(typeof(Cliente), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetById([FromRoute] string idCliente)
        {
            var result = await _clienteServico.ConsultarPorId(idCliente).ConfigureAwait(false);

            if (result.IsFailure)
            {
                if (result.Messages.Contains("Cliente não encontrado."))
                    return NotFound(result.Messages);

                return BadRequest(result.Messages);
            }

            return Ok(result.Value);
        }
    }
}
