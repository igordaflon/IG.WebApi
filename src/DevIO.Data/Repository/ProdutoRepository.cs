using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using DevIO.Business.Models.Exceptions;
using DevIO.Data.Context;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DevIO.Data.Repository
{
    public class ProdutoRepository : Repository<Produto>, IProdutoRepository
    {
        public ProdutoRepository(MeuDbContext context) : base(context) { }

        public async Task<Produto> ObterProdutoFornecedor(Guid id)
        {
            return await Db.Produtos.AsNoTracking().Include(f => f.Fornecedor)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Produto>> ObterProdutosFornecedores()
        {
            return await Db.Produtos.AsNoTracking().Include(f => f.Fornecedor)
                .OrderBy(p => p.Nome).ToListAsync();
        }

        public async Task<IEnumerable<Produto>> ObterProdutosPorFornecedor(Guid fornecedorId)
        {
            return await Buscar(p => p.FornecedorId == fornecedorId);
        }

        public async Task<IEnumerable<Produto>> ObterProdutosFornecedoresPorNome(string termo, CancellationToken cancellationToken)
        {
            return await Db.Produtos.AsNoTracking().Include(f => f.Fornecedor)
                .Where(p => p.Nome.ToLower().Contains(termo))
                .OrderBy(p => p.Nome).ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Produto>> ObterProdutosFornecedoresPaginados(int pular, int tomar, CancellationToken cancellationToken)
        {
            return await Db.Produtos.AsNoTracking().Include(f => f.Fornecedor)
                .OrderBy(p => p.Nome).ThenBy(p => p.Id)
                .Skip(pular).Take(tomar)
                .ToListAsync(cancellationToken);
        }

        public async Task<int> ContarProdutos(CancellationToken cancellationToken)
        {
            return await Db.Produtos.CountAsync(cancellationToken);
        }

        public async Task<bool> ExisteSkuNoFornecedor(Guid fornecedorId, string sku, Guid? produtoIdIgnorado, CancellationToken cancellationToken)
        {
            var consulta = Db.Produtos.AsNoTracking()
                .Where(p => p.FornecedorId == fornecedorId && p.Sku == sku);

            if (produtoIdIgnorado.HasValue)
                consulta = consulta.Where(p => p.Id != produtoIdIgnorado.Value);

            return await consulta.AnyAsync(cancellationToken);
        }

        public async Task<Guid?> ObterFornecedorIdDoProduto(Guid id, CancellationToken cancellationToken)
        {
            return await Db.Produtos.AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => (Guid?)p.FornecedorId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        public override async Task Adicionar(Produto entity)
        {
            try
            {
                await base.Adicionar(entity);
            }
            catch (DbUpdateException ex) when (EhViolacaoDeIndiceUnico(ex))
            {
                throw new ProdutoSkuDuplicadoException(ex);
            }
        }

        public override async Task Atualizar(Produto entity)
        {
            try
            {
                await base.Atualizar(entity);
            }
            catch (DbUpdateException ex) when (EhViolacaoDeIndiceUnico(ex))
            {
                throw new ProdutoSkuDuplicadoException(ex);
            }
        }

        private static bool EhViolacaoDeIndiceUnico(DbUpdateException ex)
        {
            // 2601: violação de índice único; 2627: violação de restrição única (SQL Server).
            return ex.InnerException is SqlException sqlException
                && (sqlException.Number == 2601 || sqlException.Number == 2627);
        }
    }
}