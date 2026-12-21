using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Models;
using DevIO.Business.Notificacoes;
using DevIO.Business.Services;
using DevIO.Business.Tests.Fakes;
using Xunit;

namespace DevIO.Business.Tests.Services
{
    public class ProdutoServiceTests
    {
        [Fact]
        public async Task BuscarPorNome_TermoComEspacos_ConsultaRepositorioComTermoSemEspacos()
        {
            var repositorio = new FakeProdutoRepository();
            var servico = new ProdutoService(repositorio, new Notificador());

            await servico.BuscarPorNome("  Café  ", CancellationToken.None);

            Assert.Equal("Café", repositorio.UltimoTermoBuscado);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task BuscarPorNome_TermoVazio_RetornaListaVaziaSemConsultarRepositorio(string nome)
        {
            var repositorio = new FakeProdutoRepository();
            var servico = new ProdutoService(repositorio, new Notificador());

            var resultado = await servico.BuscarPorNome(nome, CancellationToken.None);

            Assert.Empty(resultado);
            Assert.Equal(0, repositorio.ChamadasBuscaPorNome);
        }

        [Fact]
        public async Task BuscarPorNome_TermoValido_RetornaProdutosDoRepositorio()
        {
            var produtos = new List<Produto> { new Produto { Nome = "Café em grão" } };
            var repositorio = new FakeProdutoRepository { ProdutosRetorno = produtos };
            var servico = new ProdutoService(repositorio, new Notificador());

            var resultado = await servico.BuscarPorNome("café", CancellationToken.None);

            Assert.Same(produtos, resultado);
        }

        [Fact]
        public async Task BuscarPorNome_TermoValido_RepassaCancellationTokenAoRepositorio()
        {
            var repositorio = new FakeProdutoRepository();
            var servico = new ProdutoService(repositorio, new Notificador());
            using var cts = new CancellationTokenSource();

            await servico.BuscarPorNome("caf", cts.Token);

            Assert.Equal(cts.Token, repositorio.UltimoCancellationToken);
        }
    }
}
