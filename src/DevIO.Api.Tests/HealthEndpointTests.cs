using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using DevIO.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Xunit;

namespace DevIO.Api.Tests
{
    // Testes do endpoint GET /health sem servidor de rede: o pipeline do Startup é montado em memória
    // e a requisição é executada diretamente. A connection string é fictícia e nunca é aberta,
    // pois o endpoint de saúde não consulta o banco.
    public class HealthEndpointTests
    {
        [Fact]
        public async Task GetHealth_AplicacaoSaudavel_Retorna200ComHealthy()
        {
            var (pipeline, services) = CriarPipeline();

            var (status, corpo, _) = await ExecutarRequisicao(pipeline, services, "/health");

            Assert.Equal(StatusCodes.Status200OK, status);
            Assert.Equal("Healthy", corpo);
        }

        [Fact]
        public async Task GetHealth_SemCredenciais_NaoExigeAutenticacao()
        {
            var (pipeline, services) = CriarPipeline();

            var (status, _, contexto) = await ExecutarRequisicao(pipeline, services, "/health");

            Assert.NotEqual(StatusCodes.Status401Unauthorized, status);
            Assert.NotEqual(StatusCodes.Status403Forbidden, status);
            Assert.NotEqual(StatusCodes.Status302Found, status);

            var endpoint = contexto.GetEndpoint();
            Assert.NotNull(endpoint);
            Assert.NotNull(endpoint.Metadata.GetMetadata<AllowAnonymousAttribute>());
            Assert.Null(endpoint.Metadata.GetMetadata<IAuthorizeData>());
        }

        [Fact]
        public async Task GetHealth_Resposta_NaoExpoeDetalhesInternos()
        {
            var (pipeline, services) = CriarPipeline();

            var (_, corpo, _) = await ExecutarRequisicao(pipeline, services, "/health");

            Assert.Equal("Healthy", corpo);
            Assert.DoesNotContain("Server=", corpo);
            Assert.DoesNotContain("Password", corpo);
            Assert.DoesNotContain("Exception", corpo);
            Assert.DoesNotContain("DefaultConnection", corpo);
            Assert.DoesNotContain("version", corpo, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task AddHealthChecks_SemChecagensRegistradas_RelatorioHealthy()
        {
            var (_, services) = CriarPipeline();

            var servico = services.GetRequiredService<HealthCheckService>();
            var relatorio = await servico.CheckHealthAsync();

            Assert.Equal(HealthStatus.Healthy, relatorio.Status);
            Assert.Empty(relatorio.Entries);
        }

        [Fact]
        public async Task GetHealth_SubRotaInexistente_Retorna404()
        {
            var (pipeline, services) = CriarPipeline();

            var (status, _, _) = await ExecutarRequisicao(pipeline, services, "/health/ready");

            Assert.Equal(StatusCodes.Status404NotFound, status);
        }

        private static (RequestDelegate pipeline, IServiceProvider services) CriarPipeline()
        {
            var configuracao = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["ConnectionStrings:DefaultConnection"] = "Server=invalido.teste;Database=Fake;User Id=fake;Password=fake;"
                })
                .Build();

            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                EnvironmentName = "Production",
                ApplicationName = "DevIO.Api",
                ContentRootPath = AppContext.BaseDirectory
            });

            var startup = new Startup(configuracao);
            startup.ConfigureServices(builder.Services);

            var app = builder.Build();

            var pipelineBuilder = new ApplicationBuilder(app.Services);
            startup.Configure(pipelineBuilder, app.Environment);

            return (pipelineBuilder.Build(), app.Services);
        }

        private static async Task<(int status, string corpo, HttpContext contexto)> ExecutarRequisicao(
            RequestDelegate pipeline, IServiceProvider services, string caminho)
        {
            var contexto = new DefaultHttpContext { RequestServices = services };
            contexto.Request.Method = HttpMethods.Get;
            contexto.Request.Scheme = "https";
            contexto.Request.Host = new HostString("localhost");
            contexto.Request.Path = caminho;
            contexto.Response.Body = new MemoryStream();

            await pipeline(contexto);

            contexto.Response.Body.Seek(0, SeekOrigin.Begin);
            using var leitor = new StreamReader(contexto.Response.Body);
            var corpo = await leitor.ReadToEndAsync();

            return (contexto.Response.StatusCode, corpo, contexto);
        }
    }
}
