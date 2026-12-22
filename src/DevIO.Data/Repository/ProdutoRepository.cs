using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DevIO.Business.Intefaces;
using DevIO.Business.Models;
using DevIO.Data.Context;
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
    }
}