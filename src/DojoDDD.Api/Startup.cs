using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.DojoDDD.Domain.Models.Clientes;
using DojoDDD.Api.DojoDDD.Domain.Models.Produtos;
using DojoDDD.Api.Infrastructure;
using DojoDDD.Api.Infrastructure.Middleware;
using DojoDDD.Api.Infrastructure.Swagger;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using Swashbuckle.AspNetCore.Swagger;
using System;
using System.IO;
using System.Reflection;

namespace DojoDDD.Api
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddLogging();

            services.Configure<SeedOptions>(Configuration.GetSection(SeedOptions.SectionName));
            services.AddSingleton<DataStore>();
            services.AddSingleton<IUnidadeDeTrabalho>(sp => sp.GetRequiredService<DataStore>());
            services.AddSingleton<IdempotencyStore>();

            services.AddTransient<IClienteRepositorio, ClienteRepositorio>();
            services.AddTransient<IProdutoRepositorio, ProdutoRepositorio>();
            services.AddTransient<IOrdemCompraRepositorio, OrdemCompraRepositorio>();

            services.AddTransient<IClienteServico, ClienteServico>();
            services.AddTransient<IProdutoServico, ProdutoServico>();
            services.AddTransient<IOrdemCompraServico, OrdemCompraServico>();

            services.AddCors(options =>
            {
                options.AddPolicy("SwaggerLocal", builder =>
                {
                    builder
                        .WithOrigins(
                            "http://localhost:64928",
                            "http://127.0.0.1:64928",
                            "http://localhost:5000",
                            "http://127.0.0.1:5000")
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

            services
                .AddMvc()
                .SetCompatibilityVersion(CompatibilityVersion.Version_2_1)
                .AddJsonOptions(options =>
                {
                    options.SerializerSettings.Converters.Add(new StringEnumConverter());
                    options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                    options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
                    options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
                });

            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var problem = new ValidationProblemDetails(context.ModelState)
                    {
                        Status = 400,
                        Title = "Requisição inválida.",
                        Instance = context.HttpContext.Request.Path,
                        Type = "https://httpstatuses.com/400"
                    };

                    return new BadRequestObjectResult(problem)
                    {
                        ContentTypes = { "application/problem+json" }
                    };
                };
            });

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new Info
                {
                    Title = "Dojo DDD API",
                    Version = "v1",
                    Description = "API de dojo DDD: clientes, produtos e ordens de compra em memória.",
                    Contact = new Contact
                    {
                        Name = "Edinaldo Sá",
                        Email = "sazinho1@hotmail.com",
                        Url = "https://github.com/Edinaldosa2"
                    }
                });
                c.DescribeAllEnumsAsStrings();
                c.OperationFilter<HeaderParameterOperationFilter>();

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    c.IncludeXmlComments(xmlPath);
            });
        }

        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
            if (env == null)
                throw new ArgumentNullException(nameof(env));

            app.UseMiddleware<CorrelationIdMiddleware>();
            app.UseMiddleware<RequestLoggingMiddleware>();
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseCors("SwaggerLocal");
            app.UseMiddleware<OptionsAllowMiddleware>();

            app.UseSwagger();
            app.UseSwaggerUI(x =>
            {
                x.SwaggerEndpoint("/swagger/v1/swagger.json", "Dojo DDD API v1");
                x.DocumentTitle = "Dojo DDD API";
            });

            app.UseMvc();
        }
    }
}
