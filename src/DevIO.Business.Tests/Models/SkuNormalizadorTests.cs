using DevIO.Business.Models;
using Xunit;

namespace DevIO.Business.Tests.Models
{
    public class SkuNormalizadorTests
    {
        [Theory]
        [InlineData(null, "")]
        [InlineData("", "")]
        [InlineData("   ", "")]
        [InlineData("  abc  ", "ABC")]
        [InlineData("abc   01", "ABC 01")]
        [InlineData("  abc   01  ", "ABC 01")]
        [InlineData("abc-01", "ABC-01")]
        public void Normalizar_ValoresDiversos_RetornaFormaNormalizada(string entrada, string esperado)
        {
            Assert.Equal(esperado, SkuNormalizador.Normalizar(entrada));
        }

        [Fact]
        public void Normalizar_TabulacaoNaoEhTratadaComoEspaco_PreservaOCaractere()
        {
            Assert.Equal("A\tB", SkuNormalizador.Normalizar("a\tb"));
        }
    }
}
