using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using DevIO.Business.Notificacoes;
using DevIO.Business.Services;
using Xunit;

namespace DevIO.Business.Tests.Services
{
    public class ProdutoServiceTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task BuscarPorNome_NomeAusente_NotificaErroSemConsultarRepositorio(string nome)
        {
            var repositorio = new ProdutoRepositoryFalso();
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var resultado = await servico.BuscarPorNome(nome, CancellationToken.None);

            Assert.Empty(resultado);
            Assert.Equal(0, repositorio.QuantidadeConsultas);
            Assert.True(notificador.TemNotificacao());
            Assert.Single(notificador.ObterNotificacoes());
        }

        [Fact]
        public async Task BuscarPorNome_NomeComEspacosEMaiusculas_NormalizaTermoAntesDaConsulta()
        {
            var repositorio = new ProdutoRepositoryFalso();
            var servico = new ProdutoService(repositorio, new Notificador());

            await servico.BuscarPorNome("  CaFé  ", CancellationToken.None);

            Assert.Equal(1, repositorio.QuantidadeConsultas);
            Assert.Equal("café", repositorio.UltimoTermo);
        }

        [Fact]
        public async Task BuscarPorNome_NomeValido_RetornaResultadoDoRepositorio()
        {
            var produtos = new List<Produto> { new Produto { Nome = "Cafe Expresso" } };
            var repositorio = new ProdutoRepositoryFalso { Resultado = produtos };
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var resultado = await servico.BuscarPorNome("cafe", CancellationToken.None);

            Assert.Same(produtos, resultado);
            Assert.False(notificador.TemNotificacao());
        }

        [Fact]
        public async Task BuscarPorNome_NomeValido_RepassaCancellationToken()
        {
            var repositorio = new ProdutoRepositoryFalso();
            var servico = new ProdutoService(repositorio, new Notificador());
            using var cts = new CancellationTokenSource();

            await servico.BuscarPorNome("cafe", cts.Token);

            Assert.Equal(cts.Token, repositorio.UltimoCancellationToken);
        }

        [Fact]
        public async Task BuscarPorNome_NenhumProdutoCorresponde_RetornaVazioSemNotificacao()
        {
            var repositorio = new ProdutoRepositoryFalso { Resultado = Enumerable.Empty<Produto>() };
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var resultado = await servico.BuscarPorNome("inexistente", CancellationToken.None);

            Assert.Empty(resultado);
            Assert.Equal(1, repositorio.QuantidadeConsultas);
            Assert.False(notificador.TemNotificacao());
        }

        private class ProdutoRepositoryFalso : IProdutoRepository
        {
            public IEnumerable<Produto> Resultado { get; set; } = Enumerable.Empty<Produto>();
            public int QuantidadeConsultas { get; private set; }
            public string UltimoTermo { get; private set; }
            public CancellationToken UltimoCancellationToken { get; private set; }

            public Task<IEnumerable<Produto>> ObterProdutosFornecedoresPorNome(string termo, CancellationToken cancellationToken)
            {
                QuantidadeConsultas++;
                UltimoTermo = termo;
                UltimoCancellationToken = cancellationToken;
                return Task.FromResult(Resultado);
            }

            public Task<IEnumerable<Produto>> ObterProdutosPorFornecedor(Guid fornecedorId) => throw new NotImplementedException();
            public Task<IEnumerable<Produto>> ObterProdutosFornecedores() => throw new NotImplementedException();
            public Task<Produto> ObterProdutoFornecedor(Guid id) => throw new NotImplementedException();
            public Task Adicionar(Produto entity) => throw new NotImplementedException();
            public Task<Produto> ObterPorId(Guid id) => throw new NotImplementedException();
            public Task<List<Produto>> ObterTodos() => throw new NotImplementedException();
            public Task Atualizar(Produto entity) => throw new NotImplementedException();
            public Task Remover(Guid id) => throw new NotImplementedException();
            public Task<IEnumerable<Produto>> Buscar(System.Linq.Expressions.Expression<Func<Produto, bool>> predicate) => throw new NotImplementedException();
            public Task<int> SaveChanges() => throw new NotImplementedException();
            public void Dispose() { }
        }
    }
}
