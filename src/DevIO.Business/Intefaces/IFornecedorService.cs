using System;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Models;

namespace DevIO.Business.Intefaces
{
    public interface IFornecedorService : IDisposable
    {
        Task<bool> Adicionar(Fornecedor fornecedor);
        Task<bool> Atualizar(Fornecedor fornecedor);
        Task<bool> Remover(Guid id);

        Task AtualizarEndereco(Endereco endereco);

        Task<ResultadoPaginado<Fornecedor>> ObterFornecedoresPaginados(int page, int pageSize, CancellationToken cancellationToken);
    }
}