using RimacAutomobill.Enums;
using RimacAutomobill.Exceptions;

namespace RimacAutomobill.Models
{
    public class Pagamento
    {
        public int IdPagamento { get; set; }

        public int IdPedido { get; set; }

        public decimal Valor { get; set; }

        public FormaPagamento FormaPagamento { get; set; }

        public StatusPagamento Status { get; set; }

        public DateTime? DataPagamento { get; set; }

        public string? IdTransacao { get; set; }

        public void Aprovar(string idTransacao, DateTime dataPagamento)
        {
            ExigirNaoAprovado();

            Status = StatusPagamento.Aprovado;
            IdTransacao = idTransacao;
            DataPagamento = dataPagamento;
        }

        public void Recusar(string idTransacao)
        {
            ExigirNaoAprovado();

            Status = StatusPagamento.Recusado;
            IdTransacao = idTransacao;
            DataPagamento = null;
        }

        private void ExigirNaoAprovado()
        {
            if (Status == StatusPagamento.Aprovado)
            {
                throw new RegraNegocioException("O pagamento já foi aprovado.");
            }
        }
    }
}
