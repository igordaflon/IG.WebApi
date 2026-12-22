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

        [Fact]
        public async Task ObterProdutosPaginados_ParametrosPadrao_ConsultaPrimeiraPaginaDeVinte()
        {
            var repositorio = new ProdutoRepositoryFalso { TotalItens = 45 };
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var resultado = await servico.ObterProdutosPaginados(PaginacaoParametros.PaginaPadrao, PaginacaoParametros.TamanhoPaginaPadrao, CancellationToken.None);

            Assert.Equal(0, repositorio.UltimoPular);
            Assert.Equal(20, repositorio.UltimoTomar);
            Assert.Equal(1, resultado.PaginaAtual);
            Assert.Equal(20, resultado.TamanhoPagina);
            Assert.False(notificador.TemNotificacao());
        }

        [Fact]
        public async Task ObterProdutosPaginados_PaginaTresComTamanhoDez_CalculaPularEConsultaUmaVez()
        {
            var repositorio = new ProdutoRepositoryFalso { TotalItens = 35 };
            var servico = new ProdutoService(repositorio, new Notificador());

            var resultado = await servico.ObterProdutosPaginados(3, 10, CancellationToken.None);

            Assert.Equal(20, repositorio.UltimoPular);
            Assert.Equal(10, repositorio.UltimoTomar);
            Assert.Equal(1, repositorio.QuantidadeConsultasPaginadas);
            Assert.Equal(1, repositorio.QuantidadeContagens);
            Assert.Equal(3, resultado.PaginaAtual);
            Assert.Equal(4, resultado.TotalPaginas);
        }

        [Fact]
        public async Task ObterProdutosPaginados_TamanhoNoLimiteMaximo_E_Aceito()
        {
            var repositorio = new ProdutoRepositoryFalso();
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var resultado = await servico.ObterProdutosPaginados(1, PaginacaoParametros.TamanhoPaginaMaximo, CancellationToken.None);

            Assert.Equal(100, resultado.TamanhoPagina);
            Assert.Equal(100, repositorio.UltimoTomar);
            Assert.False(notificador.TemNotificacao());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task ObterProdutosPaginados_PageInvalida_NotificaSemConsultarRepositorio(int page)
        {
            var repositorio = new ProdutoRepositoryFalso();
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var resultado = await servico.ObterProdutosPaginados(page, 20, CancellationToken.None);

            Assert.Empty(resultado.Itens);
            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
            Assert.Equal(0, repositorio.QuantidadeContagens);
            Assert.Single(notificador.ObterNotificacoes());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        [InlineData(101)]
        [InlineData(int.MaxValue)]
        public async Task ObterProdutosPaginados_PageSizeInvalido_NotificaSemConsultarRepositorio(int pageSize)
        {
            var repositorio = new ProdutoRepositoryFalso();
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var resultado = await servico.ObterProdutosPaginados(1, pageSize, CancellationToken.None);

            Assert.Empty(resultado.Itens);
            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
            Assert.Equal(0, repositorio.QuantidadeContagens);
            Assert.Single(notificador.ObterNotificacoes());
        }

        [Fact]
        public async Task ObterProdutosPaginados_PaginaAlemDoLimiteSuportado_NotificaSemConsultarRepositorio()
        {
            var repositorio = new ProdutoRepositoryFalso();
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            await servico.ObterProdutosPaginados(int.MaxValue, 100, CancellationToken.None);

            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
            Assert.True(notificador.TemNotificacao());
        }

        [Fact]
        public async Task ObterProdutosPaginados_BaseVazia_RetornaVazioComTotaisZeroSemNotificacao()
        {
            var repositorio = new ProdutoRepositoryFalso { TotalItens = 0 };
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var resultado = await servico.ObterProdutosPaginados(1, 20, CancellationToken.None);

            Assert.Empty(resultado.Itens);
            Assert.Equal(0, resultado.TotalItens);
            Assert.Equal(0, resultado.TotalPaginas);
            Assert.False(notificador.TemNotificacao());
        }

        [Fact]
        public async Task ObterProdutosPaginados_PaginaAlemDaUltima_RetornaVazioComMetadadosReais()
        {
            var repositorio = new ProdutoRepositoryFalso { TotalItens = 45 };
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var resultado = await servico.ObterProdutosPaginados(5, 20, CancellationToken.None);

            Assert.Empty(resultado.Itens);
            Assert.Equal(5, resultado.PaginaAtual);
            Assert.Equal(45, resultado.TotalItens);
            Assert.Equal(3, resultado.TotalPaginas);
            Assert.False(notificador.TemNotificacao());
        }

        [Fact]
        public async Task ObterProdutosPaginados_ConsultaValida_RetornaItensDoRepositorioComMetadados()
        {
            var produtos = new List<Produto> { new Produto { Nome = "Cafe Expresso" }, new Produto { Nome = "Cafe Longo" } };
            var repositorio = new ProdutoRepositoryFalso { ItensPaginados = produtos, TotalItens = 42 };
            var servico = new ProdutoService(repositorio, new Notificador());

            var resultado = await servico.ObterProdutosPaginados(2, 20, CancellationToken.None);

            Assert.Same(produtos, resultado.Itens);
            Assert.Equal(2, resultado.PaginaAtual);
            Assert.Equal(20, resultado.TamanhoPagina);
            Assert.Equal(42, resultado.TotalItens);
            Assert.Equal(3, resultado.TotalPaginas);
        }

        [Fact]
        public async Task ObterProdutosPaginados_ConsultaValida_RepassaCancellationTokenParaAsDuasConsultas()
        {
            var repositorio = new ProdutoRepositoryFalso();
            var servico = new ProdutoService(repositorio, new Notificador());
            using var cts = new CancellationTokenSource();

            await servico.ObterProdutosPaginados(1, 20, cts.Token);

            Assert.Equal(cts.Token, repositorio.UltimoCancellationTokenPaginado);
            Assert.Equal(cts.Token, repositorio.UltimoCancellationTokenContagem);
        }

        private class ProdutoRepositoryFalso : IProdutoRepository
        {
            public IEnumerable<Produto> Resultado { get; set; } = Enumerable.Empty<Produto>();
            public int QuantidadeConsultas { get; private set; }
            public string UltimoTermo { get; private set; }
            public CancellationToken UltimoCancellationToken { get; private set; }

            public IEnumerable<Produto> ItensPaginados { get; set; } = Enumerable.Empty<Produto>();
            public int TotalItens { get; set; }
            public int QuantidadeConsultasPaginadas { get; private set; }
            public int QuantidadeContagens { get; private set; }
            public int UltimoPular { get; private set; }
            public int UltimoTomar { get; private set; }
            public CancellationToken UltimoCancellationTokenPaginado { get; private set; }
            public CancellationToken UltimoCancellationTokenContagem { get; private set; }

            public Task<IEnumerable<Produto>> ObterProdutosFornecedoresPorNome(string termo, CancellationToken cancellationToken)
            {
                QuantidadeConsultas++;
                UltimoTermo = termo;
                UltimoCancellationToken = cancellationToken;
                return Task.FromResult(Resultado);
            }

            public Task<IEnumerable<Produto>> ObterProdutosFornecedoresPaginados(int pular, int tomar, CancellationToken cancellationToken)
            {
                QuantidadeConsultasPaginadas++;
                UltimoPular = pular;
                UltimoTomar = tomar;
                UltimoCancellationTokenPaginado = cancellationToken;
                return Task.FromResult(ItensPaginados);
            }

            public Task<int> ContarProdutos(CancellationToken cancellationToken)
            {
                QuantidadeContagens++;
                UltimoCancellationTokenContagem = cancellationToken;
                return Task.FromResult(TotalItens);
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
