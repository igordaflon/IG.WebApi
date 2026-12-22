using System;

namespace DevIO.Business.Models
{
    public sealed record PaginacaoParametros
    {
        public const int PaginaPadrao = 1;
        public const int TamanhoPaginaPadrao = 20;
        public const int TamanhoPaginaMaximo = 100;

        public PaginacaoParametros(int page = PaginaPadrao, int pageSize = TamanhoPaginaPadrao)
        {
            var erro = ObterErro(page, pageSize);
            if (erro != null) throw new ArgumentOutOfRangeException(nameof(page), erro);

            Page = page;
            PageSize = pageSize;
        }

        public int Page { get; }

        public int PageSize { get; }

        public int Pular => (Page - 1) * PageSize;

        /// <summary>
        /// Retorna a mensagem de erro para os parâmetros informados, ou null quando são válidos.
        /// </summary>
        public static string ObterErro(int page, int pageSize)
        {
            if (page < 1)
                return "O parâmetro page deve ser maior ou igual a 1";

            if (pageSize < 1 || pageSize > TamanhoPaginaMaximo)
                return $"O parâmetro pageSize deve estar entre 1 e {TamanhoPaginaMaximo}";

            if ((long)(page - 1) * pageSize > int.MaxValue)
                return "A página solicitada está além do limite suportado";

            return null;
        }
    }
}
