using DojoDDD.Api.Helpers;
using DojoDDD.Api.Infrastructure.Middleware;
using DojoDDD.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DojoDDD.Api.Controllers
{
    [ApiController]
    [Produces("application/json")]
    public abstract class ApiControllerBase : Controller
    {
        protected IActionResult FromResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
                return Ok(result.Value);

            return FromFailure(result);
        }

        protected IActionResult FromFailure(Result result)
        {
            var status = StatusFromKind(result.Kind);
            var problem = CreateProblem(status, result);
            return StatusCode(status, problem);
        }

        protected void SetPaginationHeaders<T>(PagedResult<T> page)
        {
            if (page == null)
                return;

            Response.Headers["X-Total-Count"] = page.TotalCount.ToString();
            Response.Headers["X-Page"] = page.Page.ToString();
            Response.Headers["X-Page-Size"] = page.PageSize.ToString();
        }

        protected ApiProblemDetails CreateProblem(int status, Result result)
        {
            var title = TitleFromStatus(status);
            var errors = result != null ? result.Messages : null;
            var detail = errors != null && errors.Count > 0
                ? string.Join(" ", errors)
                : title;

            return new ApiProblemDetails
            {
                Title = title,
                Detail = detail,
                Status = status,
                Instance = HttpContext.Request.Path,
                Type = "https://httpstatuses.com/" + status,
                CorrelationId = CorrelationId(),
                Errors = errors
            };
        }

        protected string CorrelationId()
        {
            if (Response.Headers.ContainsKey(CorrelationIdMiddleware.HeaderName))
                return Response.Headers[CorrelationIdMiddleware.HeaderName].ToString();

            return HttpContext.TraceIdentifier;
        }

        private static int StatusFromKind(ResultKind kind)
        {
            switch (kind)
            {
                case ResultKind.NotFound:
                    return StatusCodes.Status404NotFound;
                case ResultKind.Conflict:
                    return StatusCodes.Status409Conflict;
                default:
                    return StatusCodes.Status400BadRequest;
            }
        }

        private static string TitleFromStatus(int status)
        {
            switch (status)
            {
                case StatusCodes.Status404NotFound:
                    return "Recurso não encontrado.";
                case StatusCodes.Status409Conflict:
                    return "Conflito de estado.";
                case StatusCodes.Status400BadRequest:
                    return "Requisição inválida.";
                default:
                    return "Erro na requisição.";
            }
        }
    }
}
