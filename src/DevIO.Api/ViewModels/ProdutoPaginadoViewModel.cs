using System.Collections.Generic;

namespace DevIO.Api.ViewModels
{
    public class ProdutoPaginadoViewModel
    {
        public IEnumerable<ProdutoViewModel> Itens { get; set; }

        public int PaginaAtual { get; set; }

        public int TamanhoPagina { get; set; }

        public int TotalItens { get; set; }

        public int TotalPaginas { get; set; }
    }
}
