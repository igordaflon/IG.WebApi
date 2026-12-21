using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;

namespace DevIO.Api.Tests.Fakes
{
    public class FakeProdutoService : IProdutoService
    {
        public int ChamadasBuscaPorNome { get; private set; }
        public string UltimoNomeBuscado { get; private set; }
        public IEnumerable<Produto> ProdutosRetorno { get; set; } = new List<Produto>();

        public Task<IEnumerable<Produto>> BuscarPorNome(string nome, CancellationToken cancellationToken)
        {
            ChamadasBuscaPorNome++;
            UltimoNomeBuscado = nome;

            return Task.FromResult(ProdutosRetorno);
        }

        // Métodos abaixo não são usados pelos testes do ProdutosController na busca.
        public Task Adicionar(Produto produto) => throw new NotSupportedException();
        public Task Atualizar(Produto produto) => throw new NotSupportedException();
        public Task Remover(Guid id) => throw new NotSupportedException();

        public void Dispose()
        {
        }
    }
}
