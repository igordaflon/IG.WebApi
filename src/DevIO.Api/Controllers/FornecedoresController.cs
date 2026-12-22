using AutoMapper;
using DevIO.Api.ViewModels;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DevIO.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FornecedoresController : MainController
    {
        private readonly IFornecedorRepository fornecedorRepository;
        private readonly IFornecedorService fornecedorService;
        private readonly IMapper mapper;
        private readonly IEnderecoRepository enderecoRepository;

        public FornecedoresController(IFornecedorRepository fornecedorRepository, IFornecedorService fornecedorService, IMapper mapper, INotificador notificador, IEnderecoRepository enderecoRepository) : base(notificador)
        {
            this.fornecedorRepository = fornecedorRepository;
            this.fornecedorService = fornecedorService;
            this.mapper = mapper;
            this.enderecoRepository = enderecoRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<FornecedorViewModel>> GetAll()
        {
            var fornecedor = mapper.Map<IEnumerable<FornecedorViewModel>>(await fornecedorRepository.ObterTodos());
            return fornecedor;
        }

        /// <summary>
        /// Lista os fornecedores em páginas, ordenados por nome e depois por id.
        /// </summary>
        /// <remarks>
        /// Parâmetros opcionais: page (padrão 1, mínimo 1) e pageSize (padrão 20, entre 1 e 100).
        /// Valores fora da faixa ou não inteiros retornam 400. Página além da última retorna 200 com itens vazios.
        /// Resposta 200: { "success": true, "data": { "itens": [...], "paginaAtual", "tamanhoPagina", "totalItens", "totalPaginas" } }.
        /// O endpoint GET /api/Fornecedores continua retornando a lista completa, sem alteração.
        /// </remarks>
        [HttpGet("paginados")]
        [ProducesResponseType(typeof(FornecedorPaginadoViewModel), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> GetPaginado([FromQuery] string page, [FromQuery] string pageSize, CancellationToken cancellationToken)
        {
            var pagina = LerInteiro(page, nameof(page), PaginacaoParametros.PaginaPadrao);
            var tamanhoPagina = LerInteiro(pageSize, nameof(pageSize), PaginacaoParametros.TamanhoPaginaPadrao);

            if (!ModelState.IsValid) return CustomResponse(ModelState);

            var resultado = await fornecedorService.ObterFornecedoresPaginados(pagina, tamanhoPagina, cancellationToken);

            if (!OperacaoValida()) return CustomResponse();

            return CustomResponse(new FornecedorPaginadoViewModel
            {
                Itens = mapper.Map<IEnumerable<FornecedorViewModel>>(resultado.Itens),
                PaginaAtual = resultado.PaginaAtual,
                TamanhoPagina = resultado.TamanhoPagina,
                TotalItens = resultado.TotalItens,
                TotalPaginas = resultado.TotalPaginas
            });
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<FornecedorViewModel>> GetById(Guid id)
        {
            var fornecedor = mapper.Map<FornecedorViewModel>(await fornecedorRepository.ObterFornecedorProdutosEndereco(id));

            if (fornecedor == null) return NotFound();

            return fornecedor;
        }

        [HttpPost]
        public async Task<ActionResult<FornecedorViewModel>> Post(FornecedorViewModel fornecedorViewModel)
        {
            if (!ModelState.IsValid) return CustomResponse(ModelState);

            await fornecedorService.Adicionar(mapper.Map<Fornecedor>(fornecedorViewModel));

            return CustomResponse(fornecedorViewModel);
        }

        [HttpPut("id:guid")]
        public async Task<ActionResult<FornecedorViewModel>> Put(Guid id, FornecedorViewModel fornecedorViewModel)
        {

            if (id != fornecedorViewModel.Id)
            {
                NotificarErro("O id informado não é o mesmo que foi passado na query");
                return CustomResponse(fornecedorViewModel);
            }

            if (!ModelState.IsValid) return CustomResponse(ModelState);

            await fornecedorService.Atualizar(mapper.Map<Fornecedor>(fornecedorViewModel));

            return CustomResponse(fornecedorViewModel);
        }

        [HttpDelete("id:guid")]
        public async Task<ActionResult<FornecedorViewModel>> Delete(Guid id)
        {
            var fornecedorViewModel = mapper.Map<FornecedorViewModel>(await fornecedorRepository.ObterFornecedorEndereco(id));

            if (fornecedorViewModel == null) return NotFound();

            await fornecedorService.Remover(id);

            return CustomResponse(fornecedorViewModel);
        }

        [HttpGet("get-address/{id:guid}")]
        public async Task<EnderecoViewModel> GetAddressById(Guid Id)
        {
            return mapper.Map<EnderecoViewModel>(await enderecoRepository.ObterPorId(Id));
        }

        [HttpPut("update-address/{id:guid}")]
        public async Task<IActionResult> UpdateAddress(Guid Id, EnderecoViewModel enderecoViewModel)
        {
            if (Id != enderecoViewModel.Id)
            {
                NotificarErro("O id informado não é o mesmo que foi passado na query");
                return CustomResponse(enderecoViewModel);
            }

            if (!ModelState.IsValid) return CustomResponse(ModelState);

            await fornecedorService.AtualizarEndereco(mapper.Map<Endereco>(enderecoViewModel));

            return CustomResponse(enderecoViewModel);
        }

    }
}
