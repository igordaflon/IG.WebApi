using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Api.Controllers;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using DevIO.Business.Notificacoes;
using DevIO.Business.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DevIO.Api.Tests
{
    public class ProdutosControllerTests
    {
        [Fact]
        public async Task GetPaginado_PageSizeAcimaDoMaximo_Retorna400SemConsultarBanco()
        {
            var repositorio = new RepositorioProdutoFalso();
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
            var repositorio = new RepositorioProdutoFalso();
            var controller = CriarController(repositorio);

            var resultado = await controller.GetPaginado(null, "0", CancellationToken.None);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.False((bool)Propriedade(badRequest.Value, "success"));
            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
        }

        [Fact]
        public async Task GetPaginado_PageZero_Retorna400SemConsultarBanco()
        {
            var repositorio = new RepositorioProdutoFalso();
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
            var repositorio = new RepositorioProdutoFalso();
            var controller = CriarController(repositorio);

            var resultado = await controller.GetPaginado("abc", null, CancellationToken.None);

            var badRequest = Assert.IsType<BadRequestObjectResult>(resultado);
            Assert.False((bool)Propriedade(badRequest.Value, "success"));
            var erros = ((IEnumerable<string>)Propriedade(badRequest.Value, "errors")).ToList();
            Assert.Contains(erros, e => e.Contains("page") && e.Contains("inteiro"));
            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
        }

        // Os casos de sucesso (200) não são testados aqui: o AutoMapper 10.1.1 falha ao montar a
        // MapperConfiguration no host de testes net10 (ArgumentException em Enumerable.MaxFloat).
        // Por isso o mapper é nulo nestes testes, e só os caminhos que retornam 400 antes do mapeamento são exercitados.
        private static ProdutosController CriarController(RepositorioProdutoFalso repositorio)
        {
            var notificador = new Notificador();
            var produtoService = new ProdutoService(repositorio, notificador);

            return new ProdutosController(notificador, repositorio, produtoService, null)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
            };
        }

        private static object Propriedade(object objeto, string nome)
        {
            return objeto.GetType().GetProperty(nome).GetValue(objeto);
        }

        private class RepositorioProdutoFalso : IProdutoRepository
        {
            public int TotalItens { get; set; }
            public int QuantidadeConsultasPaginadas { get; private set; }

            public Task<IEnumerable<Produto>> ObterProdutosFornecedoresPaginados(int pular, int tomar, CancellationToken cancellationToken)
            {
                QuantidadeConsultasPaginadas++;
                return Task.FromResult(Enumerable.Empty<Produto>());
            }

            public Task<int> ContarProdutos(CancellationToken cancellationToken) => Task.FromResult(TotalItens);

            public Task<bool> ExisteSkuNoFornecedor(Guid fornecedorId, string sku, Guid? produtoIdIgnorado, CancellationToken cancellationToken) => throw new NotImplementedException();
            public Task<Guid?> ObterFornecedorIdDoProduto(Guid id, CancellationToken cancellationToken) => throw new NotImplementedException();

            public Task<IEnumerable<Produto>> ObterProdutosPorFornecedor(Guid fornecedorId) => throw new NotImplementedException();
            public Task<IEnumerable<Produto>> ObterProdutosFornecedores() => throw new NotImplementedException();
            public Task<Produto> ObterProdutoFornecedor(Guid id) => throw new NotImplementedException();
            public Task<IEnumerable<Produto>> ObterProdutosFornecedoresPorNome(string termo, CancellationToken cancellationToken) => throw new NotImplementedException();
            public Task Adicionar(Produto entity) => throw new NotImplementedException();
            public Task<Produto> ObterPorId(Guid id) => throw new NotImplementedException();
            public Task<List<Produto>> ObterTodos() => throw new NotImplementedException();
            public Task Atualizar(Produto entity) => throw new NotImplementedException();
            public Task Remover(Guid id) => throw new NotImplementedException();
            public Task<IEnumerable<Produto>> Buscar(Expression<Func<Produto, bool>> predicate) => throw new NotImplementedException();
            public Task<int> SaveChanges() => throw new NotImplementedException();
            public void Dispose() { }
        }
    }
}
