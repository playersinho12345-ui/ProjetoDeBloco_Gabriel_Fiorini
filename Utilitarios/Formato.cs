using System.Globalization;

namespace RimacAutomobill.Utilitarios
{
    public static class Formato
    {
        private static readonly CultureInfo Brasil = CultureInfo.GetCultureInfo("pt-BR");

        public static string Brl(decimal valor)
        {
            return valor.ToString("C", Brasil);
        }

        public static string Data(DateTime? data)
        {
            return data.HasValue ? data.Value.ToString("dd/MM/yyyy", Brasil) : "-";
        }
    }
}
