using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace DojoDDD.Api.Infrastructure.Middleware
{
    public class CorrelationIdMiddleware
    {
        public const string HeaderName = "X-Correlation-Id";

        private readonly RequestDelegate _next;

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var correlationId = context.Request.Headers.ContainsKey(HeaderName)
                ? context.Request.Headers[HeaderName].ToString()
                : context.TraceIdentifier;

            if (string.IsNullOrWhiteSpace(correlationId))
                correlationId = Guid.NewGuid().ToString();

            context.TraceIdentifier = correlationId;
            context.Response.OnStarting(() =>
            {
                context.Response.Headers[HeaderName] = correlationId;
                context.Response.Headers["X-API-Version"] = "1";
                return Task.CompletedTask;
            });

            await _next(context).ConfigureAwait(false);
        }
    }
}
