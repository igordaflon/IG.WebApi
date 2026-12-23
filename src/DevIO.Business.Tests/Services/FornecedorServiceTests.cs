using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using DevIO.Business.Notificacoes;
using DevIO.Business.Services;
using Xunit;

namespace DevIO.Business.Tests.Services
{
    public class FornecedorServiceTests
    {
        [Fact]
        public async Task ObterFornecedoresPaginados_ParametrosPadrao_ConsultaPrimeiraPaginaDeVinte()
        {
            var repositorio = new FornecedorRepositoryFalso { TotalItens = 45 };
            var notificador = new Notificador();
            var servico = new FornecedorService(repositorio, null, notificador);

            var resultado = await servico.ObterFornecedoresPaginados(PaginacaoParametros.PaginaPadrao, PaginacaoParametros.TamanhoPaginaPadrao, CancellationToken.None);

            Assert.Equal(0, repositorio.UltimoPular);
            Assert.Equal(20, repositorio.UltimoTomar);
            Assert.Equal(1, resultado.PaginaAtual);
            Assert.Equal(20, resultado.TamanhoPagina);
            Assert.False(notificador.TemNotificacao());
        }

        [Fact]
        public async Task ObterFornecedoresPaginados_PaginaTresComTamanhoDez_CalculaPularEConsultaUmaVez()
        {
            var repositorio = new FornecedorRepositoryFalso { TotalItens = 35 };
            var servico = new FornecedorService(repositorio, null, new Notificador());

            var resultado = await servico.ObterFornecedoresPaginados(3, 10, CancellationToken.None);

            Assert.Equal(20, repositorio.UltimoPular);
            Assert.Equal(10, repositorio.UltimoTomar);
            Assert.Equal(1, repositorio.QuantidadeConsultasPaginadas);
            Assert.Equal(1, repositorio.QuantidadeContagens);
            Assert.Equal(3, resultado.PaginaAtual);
            Assert.Equal(4, resultado.TotalPaginas);
        }

        [Fact]
        public async Task ObterFornecedoresPaginados_TamanhoNoLimiteMaximo_E_Aceito()
        {
            var repositorio = new FornecedorRepositoryFalso();
            var notificador = new Notificador();
            var servico = new FornecedorService(repositorio, null, notificador);

            var resultado = await servico.ObterFornecedoresPaginados(1, PaginacaoParametros.TamanhoPaginaMaximo, CancellationToken.None);

            Assert.Equal(100, resultado.TamanhoPagina);
            Assert.Equal(100, repositorio.UltimoTomar);
            Assert.False(notificador.TemNotificacao());
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(int.MinValue)]
        public async Task ObterFornecedoresPaginados_PageInvalida_NotificaSemConsultarRepositorio(int page)
        {
            var repositorio = new FornecedorRepositoryFalso();
            var notificador = new Notificador();
            var servico = new FornecedorService(repositorio, null, notificador);

            var resultado = await servico.ObterFornecedoresPaginados(page, 20, CancellationToken.None);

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
        public async Task ObterFornecedoresPaginados_PageSizeInvalido_NotificaSemConsultarRepositorio(int pageSize)
        {
            var repositorio = new FornecedorRepositoryFalso();
            var notificador = new Notificador();
            var servico = new FornecedorService(repositorio, null, notificador);

            var resultado = await servico.ObterFornecedoresPaginados(1, pageSize, CancellationToken.None);

            Assert.Empty(resultado.Itens);
            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
            Assert.Equal(0, repositorio.QuantidadeContagens);
            Assert.Single(notificador.ObterNotificacoes());
        }

        [Fact]
        public async Task ObterFornecedoresPaginados_PaginaAlemDoLimiteSuportado_NotificaSemConsultarRepositorio()
        {
            var repositorio = new FornecedorRepositoryFalso();
            var notificador = new Notificador();
            var servico = new FornecedorService(repositorio, null, notificador);

            await servico.ObterFornecedoresPaginados(int.MaxValue, 100, CancellationToken.None);

            Assert.Equal(0, repositorio.QuantidadeConsultasPaginadas);
            Assert.True(notificador.TemNotificacao());
        }

        [Fact]
        public async Task ObterFornecedoresPaginados_BaseVazia_RetornaVazioComTotaisZeroSemNotificacao()
        {
            var repositorio = new FornecedorRepositoryFalso { TotalItens = 0 };
            var notificador = new Notificador();
            var servico = new FornecedorService(repositorio, null, notificador);

            var resultado = await servico.ObterFornecedoresPaginados(1, 20, CancellationToken.None);

            Assert.Empty(resultado.Itens);
            Assert.Equal(0, resultado.TotalItens);
            Assert.Equal(0, resultado.TotalPaginas);
            Assert.False(notificador.TemNotificacao());
        }

        [Fact]
        public async Task ObterFornecedoresPaginados_PaginaAlemDaUltima_RetornaVazioComMetadadosReais()
        {
            var repositorio = new FornecedorRepositoryFalso { TotalItens = 45 };
            var notificador = new Notificador();
            var servico = new FornecedorService(repositorio, null, notificador);

            var resultado = await servico.ObterFornecedoresPaginados(5, 20, CancellationToken.None);

            Assert.Empty(resultado.Itens);
            Assert.Equal(5, resultado.PaginaAtual);
            Assert.Equal(45, resultado.TotalItens);
            Assert.Equal(3, resultado.TotalPaginas);
            Assert.False(notificador.TemNotificacao());
        }

        [Fact]
        public async Task ObterFornecedoresPaginados_ConsultaValida_RetornaItensDoRepositorioComMetadados()
        {
            var fornecedores = new List<Fornecedor> { new Fornecedor { Nome = "Alfa" }, new Fornecedor { Nome = "Beta" } };
            var repositorio = new FornecedorRepositoryFalso { ItensPaginados = fornecedores, TotalItens = 42 };
            var servico = new FornecedorService(repositorio, null, new Notificador());

            var resultado = await servico.ObterFornecedoresPaginados(2, 20, CancellationToken.None);

            Assert.Same(fornecedores, resultado.Itens);
            Assert.Equal(2, resultado.PaginaAtual);
            Assert.Equal(20, resultado.TamanhoPagina);
            Assert.Equal(42, resultado.TotalItens);
            Assert.Equal(3, resultado.TotalPaginas);
        }

        [Fact]
        public async Task ObterFornecedoresPaginados_ConsultaValida_RepassaCancellationTokenParaAsDuasConsultas()
        {
            var repositorio = new FornecedorRepositoryFalso();
            var servico = new FornecedorService(repositorio, null, new Notificador());
            using var cts = new CancellationTokenSource();

            await servico.ObterFornecedoresPaginados(1, 20, cts.Token);

            Assert.Equal(cts.Token, repositorio.UltimoCancellationTokenPaginado);
            Assert.Equal(cts.Token, repositorio.UltimoCancellationTokenContagem);
        }

        private class FornecedorRepositoryFalso : IFornecedorRepository
        {
            public IEnumerable<Fornecedor> ItensPaginados { get; set; } = Enumerable.Empty<Fornecedor>();
            public int TotalItens { get; set; }
            public int QuantidadeConsultasPaginadas { get; private set; }
            public int QuantidadeContagens { get; private set; }
            public int UltimoPular { get; private set; }
            public int UltimoTomar { get; private set; }
            public CancellationToken UltimoCancellationTokenPaginado { get; private set; }
            public CancellationToken UltimoCancellationTokenContagem { get; private set; }

            public Task<IEnumerable<Fornecedor>> ObterFornecedoresPaginados(int pular, int tomar, CancellationToken cancellationToken)
            {
                QuantidadeConsultasPaginadas++;
                UltimoPular = pular;
                UltimoTomar = tomar;
                UltimoCancellationTokenPaginado = cancellationToken;
                return Task.FromResult(ItensPaginados);
            }

            public Task<int> ContarFornecedores(CancellationToken cancellationToken)
            {
                QuantidadeContagens++;
                UltimoCancellationTokenContagem = cancellationToken;
                return Task.FromResult(TotalItens);
            }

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
