using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Models;

namespace DevIO.Business.Intefaces
{
    public interface IFornecedorRepository : IRepository<Fornecedor>
    {
        Task<Fornecedor> ObterFornecedorEndereco(Guid id);
        Task<Fornecedor> ObterFornecedorProdutosEndereco(Guid id);
        Task<IEnumerable<Fornecedor>> ObterFornecedoresPaginados(int pular, int tomar, CancellationToken cancellationToken);
        Task<int> ContarFornecedores(CancellationToken cancellationToken);
    }
}