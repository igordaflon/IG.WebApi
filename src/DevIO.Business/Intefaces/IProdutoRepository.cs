using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Models;

namespace DevIO.Business.Intefaces
{
    public interface IProdutoRepository : IRepository<Produto>
    {
        Task<IEnumerable<Produto>> ObterProdutosPorFornecedor(Guid fornecedorId);
        Task<IEnumerable<Produto>> ObterProdutosFornecedores();
        Task<Produto> ObterProdutoFornecedor(Guid id);
        Task<IEnumerable<Produto>> ObterProdutosFornecedoresPorNome(string termo, CancellationToken cancellationToken);
        Task<IEnumerable<Produto>> ObterProdutosFornecedoresPaginados(int pular, int tomar, CancellationToken cancellationToken);
        Task<int> ContarProdutos(CancellationToken cancellationToken);
        Task<bool> ExisteSkuNoFornecedor(Guid fornecedorId, string sku, Guid? produtoIdIgnorado, CancellationToken cancellationToken);
        Task<Guid?> ObterFornecedorIdDoProduto(Guid id, CancellationToken cancellationToken);
    }
}