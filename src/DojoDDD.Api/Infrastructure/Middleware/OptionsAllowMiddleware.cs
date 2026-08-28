using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace DojoDDD.Api.Infrastructure.Middleware
{
    public class OptionsAllowMiddleware
    {
        private readonly RequestDelegate _next;

        public OptionsAllowMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (HttpMethods.IsOptions(context.Request.Method)
                && !context.Request.Headers.ContainsKey("Origin"))
            {
                context.Response.Headers["Allow"] = "GET, POST, PATCH, HEAD, OPTIONS";
                context.Response.StatusCode = StatusCodes.Status204NoContent;
                return;
            }

            await _next(context).ConfigureAwait(false);
        }
    }
}
