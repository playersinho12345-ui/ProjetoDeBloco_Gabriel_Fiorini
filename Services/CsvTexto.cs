namespace RimacAutomobill.Services
{
    public static class CsvTexto
    {
        // O CSV usa vírgula como separador; remove caracteres que quebrariam a linha.
        public static string Limpar(string? texto)
        {
            if (string.IsNullOrEmpty(texto))
            {
                return string.Empty;
            }

            return texto.Replace(",", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        }
    }
}
