using RimacAutomobill.Enums;

namespace RimacAutomobill.Services
{
    // Simula o gateway externo: aprova qualquer valor positivo.
    public class GatewayPagamentoSimulado : IGatewayPagamento
    {
        public ResultadoGateway Processar(decimal valor, FormaPagamento forma)
        {
            string idTransacao = "TX-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();

            return new ResultadoGateway(valor > 0, idTransacao);
        }
    }
}
