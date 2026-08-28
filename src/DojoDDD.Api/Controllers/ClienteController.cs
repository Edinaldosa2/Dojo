using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.Helpers;
using DojoDDD.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace DojoDDD.Api.Controllers
{
    /// <summary>Consulta e atualização limitada de clientes.</summary>
    [Route("api/v1/clientes")]
    public class ClienteController : ApiControllerBase
    {
        private readonly IClienteServico _clienteServico;
        private readonly IOrdemCompraServico _ordemCompraServico;

        public ClienteController(IClienteServico clienteServico, IOrdemCompraServico ordemCompraServico)
        {
            _clienteServico = clienteServico;
            _ordemCompraServico = ordemCompraServico;
        }

        /// <summary>Lista clientes com filtro, ordenação e paginação.</summary>
        [HttpGet]
        [HttpHead]
        [ProducesResponseType(typeof(PagedResult<Cliente>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Get([FromQuery] ClienteFiltro filtro, CancellationToken cancellationToken)
        {
            var result = await _clienteServico.Consultar(filtro, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return FromFailure(result);

            SetPaginationHeaders(result.Value);
            return Ok(result.Value);
        }

        /// <summary>Obtém um cliente pelo identificador.</summary>
        [HttpGet("{idCliente}")]
        [HttpHead("{idCliente}")]
        [ProducesResponseType(typeof(Cliente), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetById([FromRoute] string idCliente, CancellationToken cancellationToken)
        {
            var result = await _clienteServico.ConsultarPorId(idCliente, cancellationToken).ConfigureAwait(false);
            return FromResult(result);
        }

        /// <summary>Consulta somente o saldo do cliente.</summary>
        [HttpGet("{idCliente}/saldo")]
        [HttpHead("{idCliente}/saldo")]
        [ProducesResponseType(typeof(ClienteSaldoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetSaldo([FromRoute] string idCliente, CancellationToken cancellationToken)
        {
            var result = await _clienteServico.ConsultarSaldo(idCliente, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return FromFailure(result);

            return Ok(new ClienteSaldoResponse { ClienteId = idCliente != null ? idCliente.Trim() : idCliente, Saldo = result.Value });
        }

        /// <summary>Lista as ordens de compra de um cliente.</summary>
        [HttpGet("{idCliente}/ordens-compra")]
        [ProducesResponseType(typeof(PagedResult<OrdemCompra>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrdens([FromRoute] string idCliente, [FromQuery] OrdemCompraFiltro filtro, CancellationToken cancellationToken)
        {
            var cliente = await _clienteServico.ConsultarPorId(idCliente, cancellationToken).ConfigureAwait(false);
            if (cliente.IsFailure)
                return FromFailure(cliente);

            filtro = filtro ?? new OrdemCompraFiltro();
            filtro.ClienteId = idCliente;
            var result = await _ordemCompraServico.Consultar(filtro, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
                return FromFailure(result);

            SetPaginationHeaders(result.Value);
            return Ok(result.Value);
        }

        /// <summary>Atualiza nome e/ou endereço do cliente. Saldo não é alterado por este endpoint.</summary>
        [HttpPatch("{idCliente}")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(Cliente), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Patch([FromRoute] string idCliente, [FromBody] AtualizarClienteRequest request, CancellationToken cancellationToken)
        {
            request = request ?? new AtualizarClienteRequest();
            var result = await _clienteServico
                .AtualizarDados(idCliente, request.Nome, request.Endereco, cancellationToken)
                .ConfigureAwait(false);

            return FromResult(result);
        }
    }
}
