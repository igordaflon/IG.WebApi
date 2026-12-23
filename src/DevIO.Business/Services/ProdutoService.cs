using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using DevIO.Business.Models.Exceptions;
using DevIO.Business.Models.Validations;

namespace DevIO.Business.Services
{
    public class ProdutoService : BaseService, IProdutoService
    {
        private const string MensagemSkuDuplicado = "Já existe um produto com este SKU para o fornecedor";
        private const string MensagemFornecedorNaoAlteravel = "O fornecedor de um produto existente não pode ser alterado";

        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository,
                              INotificador notificador) : base(notificador)
        {
            _produtoRepository = produtoRepository;
        }

        public async Task Adicionar(Produto produto)
        {
            produto.Sku = SkuNormalizador.Normalizar(produto.Sku);

            if (!ExecutarValidacao(new ProdutoValidation(), produto)) return;

            if (await SkuJaExisteNoFornecedor(produto.FornecedorId, produto.Sku, null)) return;

            try
            {
                await _produtoRepository.Adicionar(produto);
            }
            catch (ProdutoSkuDuplicadoException)
            {
                Notificar(MensagemSkuDuplicado);
            }
        }

        public async Task Atualizar(Produto produto)
        {
            produto.Sku = SkuNormalizador.Normalizar(produto.Sku);

            if (!ExecutarValidacao(new ProdutoValidation(), produto)) return;

            var fornecedorIdPersistido = await _produtoRepository.ObterFornecedorIdDoProduto(produto.Id, CancellationToken.None);

            if (fornecedorIdPersistido.HasValue && fornecedorIdPersistido.Value != produto.FornecedorId)
            {
                Notificar(MensagemFornecedorNaoAlteravel);
                return;
            }

            if (await SkuJaExisteNoFornecedor(produto.FornecedorId, produto.Sku, produto.Id)) return;

            try
            {
                await _produtoRepository.Atualizar(produto);
            }
            catch (ProdutoSkuDuplicadoException)
            {
                Notificar(MensagemSkuDuplicado);
            }
        }

        private async Task<bool> SkuJaExisteNoFornecedor(Guid fornecedorId, string sku, Guid? produtoIdIgnorado)
        {
            var existe = await _produtoRepository.ExisteSkuNoFornecedor(fornecedorId, sku, produtoIdIgnorado, CancellationToken.None);

            if (existe) Notificar(MensagemSkuDuplicado);

            return existe;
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

        public async Task<ResultadoPaginado<Produto>> ObterProdutosPaginados(int page, int pageSize, CancellationToken cancellationToken)
        {
            var erro = PaginacaoParametros.ObterErro(page, pageSize);
            if (erro != null)
            {
                Notificar(erro);
                return new ResultadoPaginado<Produto>(Enumerable.Empty<Produto>(), page, pageSize, 0);
            }

            var parametros = new PaginacaoParametros(page, pageSize);

            var itens = await _produtoRepository.ObterProdutosFornecedoresPaginados(parametros.Pular, parametros.PageSize, cancellationToken);
            var totalItens = await _produtoRepository.ContarProdutos(cancellationToken);

            return new ResultadoPaginado<Produto>(itens, parametros.Page, parametros.PageSize, totalItens);
        }

        public void Dispose()
        {
            _produtoRepository?.Dispose();
        }
    }
}