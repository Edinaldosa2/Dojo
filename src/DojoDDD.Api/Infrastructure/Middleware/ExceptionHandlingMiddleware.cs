using DojoDDD.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Net;
using System.Threading.Tasks;

namespace DojoDDD.Api.Infrastructure.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Falha não tratada em {Method} {Path}", context.Request.Method, context.Request.Path);
                await WriteProblem(context).ConfigureAwait(false);
            }
        }

        private static async Task WriteProblem(HttpContext context)
        {
            if (context.Response.HasStarted)
                return;

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/problem+json";

            var correlationId = context.Response.Headers.ContainsKey(CorrelationIdMiddleware.HeaderName)
                ? context.Response.Headers[CorrelationIdMiddleware.HeaderName].ToString()
                : context.TraceIdentifier;

            var problem = new ApiProblemDetails
            {
                Title = "Erro interno do servidor.",
                Detail = "Ocorreu um erro inesperado. Consulte o correlation id.",
                Status = StatusCodes.Status500InternalServerError,
                Instance = context.Request.Path,
                Type = "https://httpstatuses.com/500",
                CorrelationId = correlationId
            };

            var json = JsonConvert.SerializeObject(problem);
            await context.Response.WriteAsync(json).ConfigureAwait(false);
        }
    }
}
