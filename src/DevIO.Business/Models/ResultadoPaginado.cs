using System.Collections.Generic;

namespace DevIO.Business.Models
{
    public sealed record ResultadoPaginado<T>(IEnumerable<T> Itens, int PaginaAtual, int TamanhoPagina, int TotalItens)
    {
        public int TotalPaginas => TotalItens == 0
            ? 0
            : (int)((TotalItens + (long)TamanhoPagina - 1) / TamanhoPagina);
    }
}
