using System.Text.RegularExpressions;

namespace DevIO.Business.Models
{
    public static class SkuNormalizador
    {
        private static readonly Regex EspacosInternos = new Regex(" {2,}", RegexOptions.CultureInvariant);

        public static string Normalizar(string sku)
        {
            if (string.IsNullOrEmpty(sku)) return string.Empty;

            var semPontas = sku.Trim(' ');

            return EspacosInternos.Replace(semPontas, " ").ToUpperInvariant();
        }
    }
}
