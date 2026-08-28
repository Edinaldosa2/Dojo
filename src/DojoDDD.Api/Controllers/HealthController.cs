using DojoDDD.Api.Infrastructure;
using DojoDDD.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;

namespace DojoDDD.Api.Controllers
{
    /// <summary>Saúde do processo: uptime e contagem das coleções em memória.</summary>
    [Route("api/v1/health")]
    public class HealthController : Controller
    {
        private readonly DataStore _dataStore;

        public HealthController(DataStore dataStore)
        {
            _dataStore = dataStore;
        }

        /// <summary>Retorna status, uptime e totais de clientes, produtos e ordens.</summary>
        [HttpGet]
        [HttpHead]
        [HttpGet("/health")]
        [Produces("application/json")]
        [ProducesResponseType(typeof(HealthResponse), StatusCodes.Status200OK)]
        public IActionResult Get(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            int clientes;
            int produtos;
            int ordens;
            lock (_dataStore.SyncRoot)
            {
                clientes = _dataStore.Clientes.Count;
                produtos = _dataStore.Produtos.Count;
                ordens = _dataStore.OrdensCompras.Count;
            }

            var uptime = DateTime.UtcNow - _dataStore.StartedAt;
            var response = new HealthResponse
            {
                Status = "Healthy",
                StartedAt = _dataStore.StartedAt,
                Uptime = uptime.ToString("c"),
                Clientes = clientes,
                Produtos = produtos,
                OrdensCompra = ordens
            };

            return Ok(response);
        }

        /// <summary>Sonda de liveness: o processo está no ar.</summary>
        [HttpGet("live")]
        [HttpHead("live")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult Live()
        {
            return Ok(new { status = "Live" });
        }
    }
}
