using System.Collections.Generic;
using DevIO.Business.Models;
using Xunit;

namespace DevIO.Business.Tests.Models
{
    public class ResultadoPaginadoTests
    {
        [Fact]
        public void TotalPaginas_SemItens_E_Zero()
        {
            var resultado = new ResultadoPaginado<int>(new List<int>(), 1, 20, 0);

            Assert.Equal(0, resultado.TotalPaginas);
        }

        [Theory]
        [InlineData(1, 20, 1)]
        [InlineData(20, 20, 1)]
        [InlineData(40, 20, 2)]
        [InlineData(41, 20, 3)]
        [InlineData(1, 1, 1)]
        [InlineData(7, 3, 3)]
        public void TotalPaginas_CalculaTetoDoTotalSobreTamanho(int totalItens, int tamanhoPagina, int esperado)
        {
            var resultado = new ResultadoPaginado<int>(new List<int>(), 1, tamanhoPagina, totalItens);

            Assert.Equal(esperado, resultado.TotalPaginas);
        }

        [Fact]
        public void Propriedades_RefletemValoresInformados()
        {
            var itens = new List<int> { 1, 2 };

            var resultado = new ResultadoPaginado<int>(itens, 3, 2, 9);

            Assert.Same(itens, resultado.Itens);
            Assert.Equal(3, resultado.PaginaAtual);
            Assert.Equal(2, resultado.TamanhoPagina);
            Assert.Equal(9, resultado.TotalItens);
            Assert.Equal(5, resultado.TotalPaginas);
        }
    }
}
