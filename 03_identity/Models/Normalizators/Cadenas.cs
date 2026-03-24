using System.Globalization;
using System.Text;

namespace _03_identity.Models.Normalizators
{
    public static class Cadenas

    {
        public static string QuitarEspacios(string cadena)

        {
            if (string.IsNullOrWhiteSpace(cadena))

            {
                return string.Empty;
            }

            // Eliminar espacios al inicio y al final
            cadena = cadena.Trim();

            // Reemplazar múltiples espacios por un solo espacio
            while (cadena.Contains("  "))
            {
                cadena = cadena.Replace("  ", " ");
            }


            return cadena;

        }
        public static string QuitarAcentos(this string cadena) =>

        new String(

        cadena.Normalize(NormalizationForm.FormD)

        .Where(c =>

        CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)

        .ToArray()

        )

        .Normalize(NormalizationForm.FormC);

    }
}
