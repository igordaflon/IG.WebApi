using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;

namespace DevIO.Business.Tests.Fakes
{
    public class FakeProdutoRepository : IProdutoRepository
    {
        public int ChamadasBuscaPorNome { get; private set; }
        public string UltimoTermoBuscado { get; private set; }
        public CancellationToken UltimoCancellationToken { get; private set; }
        public IEnumerable<Produto> ProdutosRetorno { get; set; } = new List<Produto>();

        public Task<IEnumerable<Produto>> ObterProdutosFornecedoresPorNome(string nome, CancellationToken cancellationToken)
        {
            ChamadasBuscaPorNome++;
            UltimoTermoBuscado = nome;
            UltimoCancellationToken = cancellationToken;

            return Task.FromResult(ProdutosRetorno);
        }

        // Métodos abaixo não são usados pelos testes de ProdutoService.
        public Task<IEnumerable<Produto>> ObterProdutosPorFornecedor(Guid fornecedorId) => throw new NotSupportedException();
        public Task<IEnumerable<Produto>> ObterProdutosFornecedores() => throw new NotSupportedException();
        public Task<Produto> ObterProdutoFornecedor(Guid id) => throw new NotSupportedException();
        public Task Adicionar(Produto entity) => throw new NotSupportedException();
        public Task<Produto> ObterPorId(Guid id) => throw new NotSupportedException();
        public Task<List<Produto>> ObterTodos() => throw new NotSupportedException();
        public Task Atualizar(Produto entity) => throw new NotSupportedException();
        public Task Remover(Guid id) => throw new NotSupportedException();
        public Task<IEnumerable<Produto>> Buscar(Expression<Func<Produto, bool>> predicate) => throw new NotSupportedException();
        public Task<int> SaveChanges() => throw new NotSupportedException();

        public void Dispose()
        {
        }
    }
}
