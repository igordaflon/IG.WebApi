using System.Collections.Generic;

namespace DevIO.Api.ViewModels
{
    public class FornecedorPaginadoViewModel
    {
        public IEnumerable<FornecedorViewModel> Itens { get; set; }

        public int PaginaAtual { get; set; }

        public int TamanhoPagina { get; set; }

        public int TotalItens { get; set; }

        public int TotalPaginas { get; set; }
    }
}
