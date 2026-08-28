using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections.Generic;

namespace DojoDDD.Api.Infrastructure.Swagger
{
    public class HeaderParameterOperationFilter : IOperationFilter
    {
        public void Apply(Operation operation, OperationFilterContext context)
        {
            if (operation.Parameters == null)
                operation.Parameters = new List<IParameter>();

            operation.Parameters.Add(new NonBodyParameter
            {
                Name = "X-Correlation-Id",
                In = "header",
                Type = "string",
                Required = false,
                Description = "Identificador de correlação. Se omitido, a API gera um."
            });

            var relativePath = context.ApiDescription.RelativePath ?? string.Empty;
            var method = context.ApiDescription.HttpMethod ?? string.Empty;
            var isPostOrdem = method.Equals("POST", StringComparison.OrdinalIgnoreCase)
                && relativePath.IndexOf("ordens-compra", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isPostOrdem)
            {
                operation.Parameters.Add(new NonBodyParameter
                {
                    Name = "Idempotency-Key",
                    In = "header",
                    Type = "string",
                    Required = false,
                    Description = "Chave de idempotência: o mesmo POST devolve a mesma ordem."
                });
            }
        }
    }
}
