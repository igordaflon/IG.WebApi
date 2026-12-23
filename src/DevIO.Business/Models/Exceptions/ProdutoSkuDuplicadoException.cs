using System;

namespace DevIO.Business.Models.Exceptions
{
    public class ProdutoSkuDuplicadoException : Exception
    {
        public ProdutoSkuDuplicadoException() : base("Já existe um produto com este SKU para o fornecedor") { }

        public ProdutoSkuDuplicadoException(Exception innerException)
            : base("Já existe um produto com este SKU para o fornecedor", innerException) { }
    }
}
