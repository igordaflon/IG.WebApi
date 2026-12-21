using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using DevIO.Business.Models.Validations;

namespace DevIO.Business.Services
{
    public class ProdutoService : BaseService, IProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository,
                              INotificador notificador) : base(notificador)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task Adicionar(Produto produto)
        {
            if (!ExecutarValidacao(new ProdutoValidation(), produto)) return;

            await _produtoRepository.Adicionar(produto);
        }

        public async Task Atualizar(Produto produto)
        {
            if (!ExecutarValidacao(new ProdutoValidation(), produto)) return;

            await _produtoRepository.Atualizar(produto);
        }

        public async Task Remover(Guid id)
        {
            await _produtoRepository.Remover(id);
        }

        public async Task<IEnumerable<Produto>> BuscarPorNome(string nome, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                Notificar("Informe o nome do produto para a busca");
                return Enumerable.Empty<Produto>();
            }

            var termo = nome.Trim().ToLowerInvariant();

            return await _produtoRepository.ObterProdutosFornecedoresPorNome(termo, cancellationToken);
        }

        public void Dispose()
        {
            _produtoRepository?.Dispose();
        }
    }
}