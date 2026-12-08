namespace RimacAutomobill.Models
{
    public record RelatorioFinanceiro(
        DateTime Inicio,
        DateTime Fim,
        int QuantidadePedidos,
        decimal TotalAprovado,
        decimal TotalPendente,
        decimal TotalRecusado);
}
