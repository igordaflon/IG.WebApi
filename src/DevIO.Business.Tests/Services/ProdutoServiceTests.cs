using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using DevIO.Business.Models.Exceptions;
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

        [Fact]
        public async Task Adicionar_SkuValido_GravaComSkuNormalizadoSemNotificacao()
        {
            var repositorio = new ProdutoRepositoryFalso();
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            await servico.Adicionar(CriarProduto(Guid.NewGuid(), "  abc   01  "));

            Assert.False(notificador.TemNotificacao());
            Assert.Equal("ABC 01", Assert.Single(repositorio.Produtos).Sku);
            Assert.Equal(1, repositorio.TotalGravacoes);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Adicionar_SkuAusenteOuSoComEspacos_NotificaSkuObrigatorioSemGravar(string sku)
        {
            var repositorio = new ProdutoRepositoryFalso();
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            await servico.Adicionar(CriarProduto(Guid.NewGuid(), sku));

            Assert.Equal("O campo Sku precisa ser fornecido", Assert.Single(notificador.ObterNotificacoes()).Mensagem);
            Assert.Empty(repositorio.Produtos);
            Assert.Equal(0, repositorio.TotalGravacoes);
        }

        [Fact]
        public async Task Adicionar_SkuCom51CaracteresAposNormalizacao_NotificaSemGravar()
        {
            var repositorio = new ProdutoRepositoryFalso();
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            await servico.Adicionar(CriarProduto(Guid.NewGuid(), new string('A', 51)));

            Assert.True(notificador.TemNotificacao());
            Assert.Empty(repositorio.Produtos);
            Assert.Equal(0, repositorio.TotalGravacoes);
        }

        [Fact]
        public async Task Adicionar_SkuDe50CaracteresComEspacosNasPontas_EAceitoAposNormalizacao()
        {
            var repositorio = new ProdutoRepositoryFalso();
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            await servico.Adicionar(CriarProduto(Guid.NewGuid(), "  " + new string('A', 50) + "  "));

            Assert.False(notificador.TemNotificacao());
            Assert.Equal(new string('A', 50), Assert.Single(repositorio.Produtos).Sku);
        }

        [Theory]
        [InlineData("ABC-01", "abc-01")]
        [InlineData("ABC-01", "  ABC-01  ")]
        [InlineData("ABC 01", "  abc   01  ")]
        public async Task Adicionar_SkuJaUsadoNoMesmoFornecedorAposNormalizacao_NotificaDuplicidadeSemGravar(string skuGravado, string skuNovo)
        {
            var fornecedorId = Guid.NewGuid();
            var repositorio = new ProdutoRepositoryFalso();
            repositorio.Produtos.Add(CriarProduto(fornecedorId, skuGravado));
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            await servico.Adicionar(CriarProduto(fornecedorId, skuNovo));

            Assert.Equal(MensagemSkuDuplicado, Assert.Single(notificador.ObterNotificacoes()).Mensagem);
            Assert.Single(repositorio.Produtos);
            Assert.Equal(0, repositorio.TotalGravacoes);
        }

        [Fact]
        public async Task Adicionar_MesmoSkuDeOutroFornecedor_EAceitoSemNotificacao()
        {
            var repositorio = new ProdutoRepositoryFalso();
            repositorio.Produtos.Add(CriarProduto(Guid.NewGuid(), "ABC-01"));
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            await servico.Adicionar(CriarProduto(Guid.NewGuid(), "ABC-01"));

            Assert.False(notificador.TemNotificacao());
            Assert.Equal(2, repositorio.Produtos.Count);
        }

        [Fact]
        public async Task Adicionar_ViolacaoDoIndiceNaGravacaoConcorrente_NotificaDuplicidadeSemLancarExcecao()
        {
            var repositorio = new ProdutoRepositoryFalso { ExcecaoAoGravar = new ProdutoSkuDuplicadoException() };
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            await servico.Adicionar(CriarProduto(Guid.NewGuid(), "ABC-01"));

            Assert.Equal(MensagemSkuDuplicado, Assert.Single(notificador.ObterNotificacoes()).Mensagem);
        }

        [Fact]
        public async Task Atualizar_MantendoProprioSku_EAceito()
        {
            var fornecedorId = Guid.NewGuid();
            var existente = CriarProduto(fornecedorId, "ABC-01");
            var repositorio = new ProdutoRepositoryFalso();
            repositorio.Produtos.Add(existente);
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var alterado = CriarProduto(fornecedorId, "abc-01", "Cafe Longo");
            alterado.Id = existente.Id;
            await servico.Atualizar(alterado);

            Assert.False(notificador.TemNotificacao());
            Assert.Equal(1, repositorio.TotalGravacoes);
            Assert.Equal("Cafe Longo", Assert.Single(repositorio.Produtos).Nome);
        }

        [Fact]
        public async Task Atualizar_ComSkuDeOutroProdutoDoMesmoFornecedor_NotificaDuplicidadeSemGravar()
        {
            var fornecedorId = Guid.NewGuid();
            var outro = CriarProduto(fornecedorId, "ABC-01");
            var existente = CriarProduto(fornecedorId, "XYZ-02");
            var repositorio = new ProdutoRepositoryFalso();
            repositorio.Produtos.Add(outro);
            repositorio.Produtos.Add(existente);
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var alterado = CriarProduto(fornecedorId, "abc-01");
            alterado.Id = existente.Id;
            await servico.Atualizar(alterado);

            Assert.Equal(MensagemSkuDuplicado, Assert.Single(notificador.ObterNotificacoes()).Mensagem);
            Assert.Equal(0, repositorio.TotalGravacoes);
            Assert.Equal("XYZ-02", repositorio.Produtos.Single(p => p.Id == existente.Id).Sku);
        }

        [Fact]
        public async Task Atualizar_ComSkuDeProdutoDeOutroFornecedor_EAceito()
        {
            var fornecedor1 = Guid.NewGuid();
            var fornecedor2 = Guid.NewGuid();
            var existente = CriarProduto(fornecedor1, "XYZ-02");
            var repositorio = new ProdutoRepositoryFalso();
            repositorio.Produtos.Add(existente);
            repositorio.Produtos.Add(CriarProduto(fornecedor2, "ABC-01"));
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var alterado = CriarProduto(fornecedor1, "ABC-01");
            alterado.Id = existente.Id;
            await servico.Atualizar(alterado);

            Assert.False(notificador.TemNotificacao());
            Assert.Equal(1, repositorio.TotalGravacoes);
        }

        [Fact]
        public async Task Atualizar_TrocaDeFornecedor_NotificaSemGravar()
        {
            var fornecedor1 = Guid.NewGuid();
            var existente = CriarProduto(fornecedor1, "ABC-01");
            var repositorio = new ProdutoRepositoryFalso();
            repositorio.Produtos.Add(existente);
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var alterado = CriarProduto(Guid.NewGuid(), "ABC-01");
            alterado.Id = existente.Id;
            await servico.Atualizar(alterado);

            Assert.Equal("O fornecedor de um produto existente não pode ser alterado", Assert.Single(notificador.ObterNotificacoes()).Mensagem);
            Assert.Equal(0, repositorio.TotalGravacoes);
            Assert.Equal(fornecedor1, Assert.Single(repositorio.Produtos).FornecedorId);
        }

        [Fact]
        public async Task Atualizar_ViolacaoDoIndiceNaGravacaoConcorrente_NotificaDuplicidadeSemLancarExcecao()
        {
            var fornecedorId = Guid.NewGuid();
            var existente = CriarProduto(fornecedorId, "ABC-01");
            var repositorio = new ProdutoRepositoryFalso { ExcecaoAoGravar = new ProdutoSkuDuplicadoException() };
            repositorio.Produtos.Add(existente);
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var alterado = CriarProduto(fornecedorId, "ABC-01");
            alterado.Id = existente.Id;
            await servico.Atualizar(alterado);

            Assert.Equal(MensagemSkuDuplicado, Assert.Single(notificador.ObterNotificacoes()).Mensagem);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("   ")]
        public async Task Atualizar_SkuAusenteOuSoComEspacos_NotificaSkuObrigatorioSemGravar(string sku)
        {
            var fornecedorId = Guid.NewGuid();
            var existente = CriarProduto(fornecedorId, "ABC-01");
            var repositorio = new ProdutoRepositoryFalso();
            repositorio.Produtos.Add(existente);
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var alterado = CriarProduto(fornecedorId, sku);
            alterado.Id = existente.Id;
            await servico.Atualizar(alterado);

            Assert.Equal("O campo Sku precisa ser fornecido", Assert.Single(notificador.ObterNotificacoes()).Mensagem);
            Assert.Equal(0, repositorio.TotalGravacoes);
            Assert.Equal("ABC-01", Assert.Single(repositorio.Produtos).Sku);
        }

        [Fact]
        public async Task Atualizar_SkuCom51CaracteresAposNormalizacao_NotificaSemGravar()
        {
            var fornecedorId = Guid.NewGuid();
            var existente = CriarProduto(fornecedorId, "ABC-01");
            var repositorio = new ProdutoRepositoryFalso();
            repositorio.Produtos.Add(existente);
            var notificador = new Notificador();
            var servico = new ProdutoService(repositorio, notificador);

            var alterado = CriarProduto(fornecedorId, new string('A', 51));
            alterado.Id = existente.Id;
            await servico.Atualizar(alterado);

            Assert.True(notificador.TemNotificacao());
            Assert.Equal(0, repositorio.TotalGravacoes);
            Assert.Equal("ABC-01", Assert.Single(repositorio.Produtos).Sku);
        }

        private const string MensagemSkuDuplicado = "Já existe um produto com este SKU para o fornecedor";

        private static Produto CriarProduto(Guid fornecedorId, string sku, string nome = "Cafe Expresso")
        {
            return new Produto
            {
                FornecedorId = fornecedorId,
                Nome = nome,
                Descricao = "Cafe expresso torrado",
                Valor = 10m,
                Sku = sku
            };
        }

        private class ProdutoRepositoryFalso : IProdutoRepository
        {
            public List<Produto> Produtos { get; } = new List<Produto>();
            public int TotalGravacoes { get; private set; }
            public Exception ExcecaoAoGravar { get; set; }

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
            public Task<bool> ExisteSkuNoFornecedor(Guid fornecedorId, string sku, Guid? produtoIdIgnorado, CancellationToken cancellationToken)
            {
                var existe = Produtos.Any(p => p.FornecedorId == fornecedorId && p.Sku == sku && p.Id != produtoIdIgnorado);
                return Task.FromResult(existe);
            }

            public Task<Guid?> ObterFornecedorIdDoProduto(Guid id, CancellationToken cancellationToken)
            {
                var produto = Produtos.FirstOrDefault(p => p.Id == id);
                return Task.FromResult<Guid?>(produto?.FornecedorId);
            }

            public Task Adicionar(Produto entity)
            {
                TotalGravacoes++;
                if (ExcecaoAoGravar != null) return Task.FromException(ExcecaoAoGravar);
                Produtos.Add(entity);
                return Task.CompletedTask;
            }

            public Task Atualizar(Produto entity)
            {
                TotalGravacoes++;
                if (ExcecaoAoGravar != null) return Task.FromException(ExcecaoAoGravar);
                var indice = Produtos.FindIndex(p => p.Id == entity.Id);
                if (indice >= 0) Produtos[indice] = entity;
                return Task.CompletedTask;
            }

            public Task<Produto> ObterPorId(Guid id) => throw new NotImplementedException();
            public Task<List<Produto>> ObterTodos() => throw new NotImplementedException();
            public Task Remover(Guid id) => throw new NotImplementedException();
            public Task<IEnumerable<Produto>> Buscar(System.Linq.Expressions.Expression<Func<Produto, bool>> predicate) => throw new NotImplementedException();
            public Task<int> SaveChanges() => throw new NotImplementedException();
            public void Dispose() { }
        }
    }
}
