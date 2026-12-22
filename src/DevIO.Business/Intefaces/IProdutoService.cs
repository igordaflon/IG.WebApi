using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Models;

namespace DevIO.Business.Intefaces
{
    public interface IProdutoService : IDisposable
    {
        Task Adicionar(Produto produto);
        Task Atualizar(Produto produto);
        Task Remover(Guid id);
        Task<IEnumerable<Produto>> BuscarPorNome(string nome, CancellationToken cancellationToken);
        Task<ResultadoPaginado<Produto>> ObterProdutosPaginados(int page, int pageSize, CancellationToken cancellationToken);
    }
}
