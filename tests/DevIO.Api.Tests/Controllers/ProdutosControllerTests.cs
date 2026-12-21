using System.Threading;
using System.Threading.Tasks;
using DevIO.Api.Controllers;
using DevIO.Api.Tests.Fakes;
using DevIO.Business.Intefaces;
using DevIO.Business.Notificacoes;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace DevIO.Api.Tests.Controllers
{
    public class ProdutosControllerTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task Buscar_NomeAusenteOuVazio_RetornaBadRequestSemConsultarServico(string nome)
        {
            var servico = new FakeProdutoService();
            var notificador = new Notificador();
            var controller = CriarController(servico, notificador);

            var resultado = await controller.Buscar(nome, CancellationToken.None);

            Assert.IsType<BadRequestObjectResult>(resultado.Result);
            Assert.True(notificador.TemNotificacao());
            Assert.Equal(0, servico.ChamadasBuscaPorNome);
        }

        // IMapper e IProdutoRepository não são usados no caminho de 400 testado aqui.
        // O caminho de sucesso (mapeamento para ProdutoViewModel) não é coberto nesta suíte:
        // a configuração do AutoMapper 10.1.1 falha ao ser montada neste ambiente (.NET 10).
        private static ProdutosController CriarController(IProdutoService servico, INotificador notificador)
        {
            return new ProdutosController(notificador, null, servico, null);
        }
    }
}
