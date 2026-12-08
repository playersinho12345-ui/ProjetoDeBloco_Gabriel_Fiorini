using RimacAutomobill.Enums;

namespace RimacAutomobill.Services
{
    public record ResultadoGateway(bool Aprovado, string IdTransacao);

    public interface IGatewayPagamento
    {
        ResultadoGateway Processar(decimal valor, FormaPagamento forma);
    }
}
