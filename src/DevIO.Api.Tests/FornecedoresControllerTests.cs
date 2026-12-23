using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using DevIO.Api.Controllers;
using DevIO.Api.ViewModels;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using DevIO.Business.Notificacoes;
using DevIO.Business.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DevIO.Api.Tests
{
    public class FornecedoresControllerTests
    {
        [Fact]
        public async Task GetPaginado_PageSizeAcimaDoMaximo_Retorna400SemConsultarBanco()
        {
            var repositorio = new RepositorioFornecedorFalso();
            var controller = CriarController(repositorio);

            var resultado = await controller.GetPaginado("1", "101", CancellationToken.None);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.False((bool)Propriedade(badRequest.Value, "success"));
            var erros = ((IEnumerable<string>)Propriedade(badRequest.Value, "errors")).ToList();
            Assert.Contains(erros, e => e.Contains("pageSize"));
            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
        }

        [Fact]
        public async Task GetPaginado_PageSizeZero_Retorna400SemConsultarBanco()
        {
            var repositorio = new RepositorioFornecedorFalso();
            var controller = CriarController(repositorio);

            var resultado = await controller.GetPaginado(null, "0", CancellationToken.None);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.False((bool)Propriedade(badRequest.Value, "success"));
            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
        }

        [Fact]
        public async Task GetPaginado_PageZero_Retorna400SemConsultarBanco()
        {
            var repositorio = new RepositorioFornecedorFalso();
            var controller = CriarController(repositorio);

            var resultado = await controller.GetPaginado("0", null, CancellationToken.None);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.False((bool)Propriedade(badRequest.Value, "success"));
            var erros = ((IEnumerable<string>)Propriedade(badRequest.Value, "errors")).ToList();
            Assert.Contains(erros, e => e.Contains("page"));
            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
        }

        [Fact]
        public async Task GetPaginado_PageNaoNumerica_Retorna400ComMensagemDeTipo()
        {
            var repositorio = new RepositorioFornecedorFalso();
            var controller = CriarController(repositorio);

            var resultado = await controller.GetPaginado("abc", null, CancellationToken.None);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.False((bool)Propriedade(badRequest.Value, "success"));
            var erros = ((IEnumerable<string>)Propriedade(badRequest.Value, "errors")).ToList();
            Assert.Contains(erros, e => e.Contains("page") && e.Contains("inteiro"));
            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
        }

        [Fact]
        public async Task GetPaginado_PageSizeNaoNumerica_Retorna400ComMensagemDeTipo()
        {
            var repositorio = new RepositorioFornecedorFalso();
            var controller = CriarController(repositorio);

            var resultado = await controller.GetPaginado(null, "dez", CancellationToken.None);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.False((bool)Propriedade(badRequest.Value, "success"));
            var erros = ((IEnumerable<string>)Propriedade(badRequest.Value, "errors")).ToList();
            Assert.Contains(erros, e => e.Contains("pageSize") && e.Contains("inteiro"));
            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
        }

        [Fact]
        public async Task GetPaginado_ParametrosValidos_RetornaEnvelopeComItensEMetadados()
        {
            var repositorio = new RepositorioFornecedorFalso
            {
                ItensPaginados = new List<Fornecedor> { new Fornecedor { Nome = "Alfa" }, new Fornecedor { Nome = "Beta" } },
                TotalItens = 42
            };
            var controller = CriarController(repositorio, DispatchProxy.Create<IMapper, MapperFalso>());

            var resultado = await controller.GetPaginado("2", "20", CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(resultado);
            Assert.True((bool)Propriedade(ok.Value, "success"));
            var envelope = Assert.IsType<FornecedorPaginadoViewModel>(Propriedade(ok.Value, "data"));
            Assert.Equal(new[] { "Alfa", "Beta" }, envelope.Itens.Select(i => i.Nome).ToArray());
            Assert.Equal(2, envelope.PaginaAtual);
            Assert.Equal(20, envelope.TamanhoPagina);
            Assert.Equal(42, envelope.TotalItens);
            Assert.Equal(3, envelope.TotalPaginas);
            Assert.Equal(20, repositorio.UltimoPular);
        }

        [Fact]
        public async Task GetPaginado_BaseVazia_RetornaItensVaziosETotalPaginasZero()
        {
            var repositorio = new RepositorioFornecedorFalso { TotalItens = 0 };
            var controller = CriarController(repositorio, DispatchProxy.Create<IMapper, MapperFalso>());

            var resultado = await controller.GetPaginado(null, null, CancellationToken.None);

            var ok = Assert.IsType<OkObjectResult>(resultado);
            var envelope = Assert.IsType<FornecedorPaginadoViewModel>(Propriedade(ok.Value, "data"));
            Assert.Empty(envelope.Itens);
            Assert.Equal(1, envelope.PaginaAtual);
            Assert.Equal(20, envelope.TamanhoPagina);
            Assert.Equal(0, envelope.TotalItens);
            Assert.Equal(0, envelope.TotalPaginas);
        }

        [Fact]
        public void GetAll_Rota_PermaneceSemTemplate()
        {
            var metodo = typeof(FornecedoresController).GetMethod(nameof(FornecedoresController.GetAll));
            var atributo = metodo.GetCustomAttribute<HttpGetAttribute>();

            Assert.NotNull(atributo);
            Assert.Null(atributo.Template);
        }

        [Fact]
        public void GetPaginado_Rota_UsaSegmentoPaginados()
        {
            var metodo = typeof(FornecedoresController).GetMethod(nameof(FornecedoresController.GetPaginado));
            var atributo = metodo.GetCustomAttribute<HttpGetAttribute>();

            Assert.NotNull(atributo);
            Assert.Equal("paginados", atributo.Template);
        }

        // O AutoMapper 10.1.1 falha ao montar a MapperConfiguration no host de testes net10
        // (ArgumentException em Enumerable.MaxFloat). Por isso os casos 200 usam um IMapper falso
        // (MapperFalso), que cobre apenas o mapeamento usado pelo controller. Os caminhos 400 não usam o mapper.
        private static FornecedoresController CriarController(RepositorioFornecedorFalso repositorio, IMapper mapper = null)
        {
            var notificador = new Notificador();
            var fornecedorService = new FornecedorService(repositorio, null, notificador);

            return new FornecedoresController(repositorio, fornecedorService, mapper, notificador, null)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
            };
        }

        private static object Propriedade(object objeto, string nome)
        {
            return objeto.GetType().GetProperty(nome).GetValue(objeto);
        }

        // Mapper falso para o único mapeamento usado por GetPaginado: IEnumerable<Fornecedor> -> IEnumerable<FornecedorViewModel>.
        public class MapperFalso : DispatchProxy
        {
            protected override object Invoke(MethodInfo targetMethod, object[] args)
            {
                if (targetMethod.Name == nameof(IMapper.Map)
                    && targetMethod.IsGenericMethod
                    && targetMethod.GetGenericArguments().Length == 1
                    && targetMethod.GetGenericArguments()[0] == typeof(IEnumerable<FornecedorViewModel>))
                {
                    var origem = (IEnumerable<Fornecedor>)args[0];
                    return origem.Select(f => new FornecedorViewModel { Id = f.Id, Nome = f.Nome, Documento = f.Documento }).ToList();
                }

                throw new NotSupportedException($"Mapeamento não previsto no teste: {targetMethod.Name}");
            }
        }

        private class RepositorioFornecedorFalso : IFornecedorRepository
        {
            public IEnumerable<Fornecedor> ItensPaginados { get; set; } = Enumerable.Empty<Fornecedor>();
            public int TotalItens { get; set; }
            public int QuantidadeConsultasPaginadas { get; private set; }
            public int UltimoPular { get; private set; }

            public Task<IEnumerable<Fornecedor>> ObterFornecedoresPaginados(int pular, int tomar, CancellationToken cancellationToken)
            {
                QuantidadeConsultasPaginadas++;
                UltimoPular = pular;
                return Task.FromResult(ItensPaginados);
            }

            public Task<int> ContarFornecedores(CancellationToken cancellationToken) => Task.FromResult(TotalItens);

            public Task<Fornecedor> ObterFornecedorEndereco(Guid id) => throw new NotImplementedException();
            public Task<Fornecedor> ObterFornecedorProdutosEndereco(Guid id) => throw new NotImplementedException();
            public Task Adicionar(Fornecedor entity) => throw new NotImplementedException();
            public Task<Fornecedor> ObterPorId(Guid id) => throw new NotImplementedException();
            public Task<List<Fornecedor>> ObterTodos() => throw new NotImplementedException();
            public Task Atualizar(Fornecedor entity) => throw new NotImplementedException();
            public Task Remover(Guid id) => throw new NotImplementedException();
            public Task<IEnumerable<Fornecedor>> Buscar(Expression<Func<Fornecedor, bool>> predicate) => throw new NotImplementedException();
            public Task<int> SaveChanges() => throw new NotImplementedException();
            public void Dispose() { }
        }
    }
}
