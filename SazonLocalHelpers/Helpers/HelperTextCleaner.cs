using System.Globalization;
using System.Text;

namespace SazonLocalHelpers.Helpers
{
    public static class HelperTextCleaner
    {
        public static string LimpiarTexto(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return "";
            string normalizado = texto.Normalize(NormalizationForm.FormD);

            StringBuilder sb = new StringBuilder();

            foreach (char c in normalizado)
            {
                UnicodeCategory categoria = CharUnicodeInfo.GetUnicodeCategory(c);
                if (categoria != UnicodeCategory.NonSpacingMark)
                {
                    if (char.IsLetterOrDigit(c))
                    {
                        sb.Append(c);
                    }
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC).ToLower();
        }
    }
}
