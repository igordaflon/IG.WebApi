using AutoMapper;
using DevIO.Api.ViewModels;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DevIO.Api.Controllers
{
    [Authorize]
    [Route("api/produtos")]
    public class ProdutosController : MainController
    {
        public readonly IProdutoRepository produtoRepository;
        public readonly IProdutoService produtoService;
        public readonly IMapper mapper;

        public ProdutosController(INotificador notificador, IProdutoRepository produtoRepository, IProdutoService produtoService, IMapper mapper) : base(notificador)
        {
            this.produtoRepository = produtoRepository;
            this.produtoService = produtoService;
            this.mapper = mapper;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IEnumerable<ProdutoViewModel>> GetAll()
        {
            return mapper.Map<IEnumerable<ProdutoViewModel>>(await produtoRepository.ObterProdutosFornecedores());
        }

        /// <summary>
        /// Lista os produtos em páginas, ordenados por nome e depois por id.
        /// </summary>
        /// <remarks>
        /// Parâmetros opcionais: page (padrão 1, mínimo 1) e pageSize (padrão 20, entre 1 e 100).
        /// Valores fora da faixa ou não inteiros retornam 400. Página além da última retorna 200 com itens vazios.
        /// Resposta 200: { "success": true, "data": { "itens": [...], "paginaAtual", "tamanhoPagina", "totalItens", "totalPaginas" } }.
        /// O endpoint GET /api/produtos continua retornando a lista completa, sem alteração.
        /// </remarks>
        [AllowAnonymous]
        [HttpGet("paginados")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> GetPaginado([FromQuery] string page, [FromQuery] string pageSize, CancellationToken cancellationToken)
        {
            var pagina = LerInteiro(page, nameof(page), PaginacaoParametros.PaginaPadrao);
            var tamanhoPagina = LerInteiro(pageSize, nameof(pageSize), PaginacaoParametros.TamanhoPaginaPadrao);

            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var resultado = await produtoService.ObterProdutosPaginados(pagina, tamanhoPagina, cancellationToken);

            if (!OperacaoValida()) return CustomResponse();

            return CustomResponse(new ProdutoPaginadoViewModel
            {
                Itens = mapper.Map<IEnumerable<ProdutoViewModel>>(resultado.Itens),
                PaginaAtual = resultado.PaginaAtual,
                TamanhoPagina = resultado.TamanhoPagina,
                TotalItens = resultado.TotalItens,
                TotalPaginas = resultado.TotalPaginas
            });
        }

        [HttpGet("buscar")]
        public async Task<ActionResult> Buscar(string nome, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var produtos = await produtoService.BuscarPorNome(nome, cancellationToken);

            return CustomResponse(mapper.Map<IEnumerable<ProdutoViewModel>>(produtos));
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ProdutoViewModel>> GetById(Guid Id)
        {
            var produtoViewModel = await ObterProduto(Id);

            if (produtoViewModel == null) return NotFound();

            return produtoViewModel;
        }


        [HttpPost]
        public async Task<ActionResult<ProdutoViewModel>> Post(ProdutoViewModel produtoViewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var imagemNome = Guid.NewGuid() + "_" + produtoViewModel.Imagem;

            if (!UploadArquivo(produtoViewModel.ImagemUpload, imagemNome))
            {
                return CustomResponse(produtoViewModel);
            }

            produtoViewModel.Imagem = imagemNome;

            var produto = mapper.Map<Produto>(produtoViewModel);
            await produtoService.Adicionar(produto);

            // Devolve o SKU normalizado, que é o valor gravado.
            produtoViewModel.Sku = produto.Sku;

            return CustomResponse(produtoViewModel);
        }


            [HttpDelete("id:guid")]
        public async Task<ActionResult<ProdutoViewModel>> Remove(Guid Id)
        {
            var produto = await ObterProduto(Id);

            if(produto == null) return NotFound();

            await produtoService.Remover(Id);

            return CustomResponse(produto);
        }

        private bool UploadArquivo(string arquivo, string imgNome)
        {
            var imageDataByteArray = Convert.FromBase64String(arquivo);

            if (string.IsNullOrEmpty(arquivo))
            {
                NotificarErro("Forneça uma imagem para esse produto");
                return false;
            }

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/imagens", imgNome);

            if (System.IO.File.Exists(filePath))
            {
                NotificarErro("Já existe um arquivo com esse nome");
                return false;
            }

            System.IO.File.WriteAllBytes(filePath, imageDataByteArray);

            return true;
        }

        private int LerInteiro(string valor, string nomeParametro, int valorPadrao)
        {
            if (valor == null) return valorPadrao;

            if (int.TryParse(valor, NumberStyles.Integer, CultureInfo.InvariantCulture, out var numero))
                return numero;

            ModelState.AddModelError(nomeParametro, $"O parâmetro {nomeParametro} deve ser um número inteiro");
            return valorPadrao;
        }

        private async Task<ProdutoViewModel> ObterProduto(Guid id)
        {
            return mapper.Map<ProdutoViewModel>(await produtoRepository.ObterProdutoFornecedor(id));
        }
    }
}
