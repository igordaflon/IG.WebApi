using System;
using DevIO.Business.Models;
using Xunit;

namespace DevIO.Business.Tests.Models
{
    public class PaginacaoParametrosTests
    {
        [Fact]
        public void Construtor_SemArgumentos_UsaPaginaUmETamanhoVinte()
        {
            var parametros = new PaginacaoParametros();

            Assert.Equal(1, parametros.Page);
            Assert.Equal(20, parametros.PageSize);
            Assert.Equal(0, parametros.Pular);
        }

        [Fact]
        public void Construtor_TamanhoNoLimiteMaximo_E_Aceito()
        {
            var parametros = new PaginacaoParametros(1, 100);

            Assert.Equal(100, parametros.PageSize);
        }

        [Theory]
        [InlineData(101)]
        [InlineData(1000)]
        [InlineData(0)]
        [InlineData(-1)]
        public void Construtor_PageSizeForaDaFaixa_LancaArgumentOutOfRange(int pageSize)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new PaginacaoParametros(1, pageSize));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Construtor_PageMenorQueUm_LancaArgumentOutOfRange(int page)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new PaginacaoParametros(page, 20));
        }

        [Theory]
        [InlineData(1, 20, 0)]
        [InlineData(2, 20, 20)]
        [InlineData(3, 10, 20)]
        [InlineData(5, 100, 400)]
        public void Pular_CalculaDeslocamentoDaPagina(int page, int pageSize, int esperado)
        {
            var parametros = new PaginacaoParametros(page, pageSize);

            Assert.Equal(esperado, parametros.Pular);
        }

        [Fact]
        public void ObterErro_ParametrosValidos_RetornaNull()
        {
            Assert.Null(PaginacaoParametros.ObterErro(1, 20));
            Assert.Null(PaginacaoParametros.ObterErro(10, 100));
        }

        [Fact]
        public void ObterErro_PageSizeAcimaDoMaximo_RetornaMensagemComLimite()
        {
            var erro = PaginacaoParametros.ObterErro(1, 101);

            Assert.NotNull(erro);
            Assert.Contains("100", erro);
        }

        [Fact]
        public void ObterErro_PaginaGrandeDemais_RetornaMensagem()
        {
            var erro = PaginacaoParametros.ObterErro(int.MaxValue, 100);

            Assert.NotNull(erro);
        }
    }
}
