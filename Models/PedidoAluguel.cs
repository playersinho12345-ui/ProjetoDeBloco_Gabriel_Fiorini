using RimacAutomobill.Enums;
using RimacAutomobill.Exceptions;

namespace RimacAutomobill.Models
{
    public class PedidoAluguel
    {
        public int IdPedido { get; set; }

        public int IdCliente { get; set; }
        public int IdCarro { get; set; }
        public int? IdFuncionarioValidador { get; set; }

        public DateTime DataPedido { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }

        public decimal ValorTotal { get; set; }

        public StatusPedido Status { get; set; }

        public DateTime? DataValidacao { get; set; }

        public string LocalRetirada { get; set; } = string.Empty;
        public DateTime? DataLiberacao { get; set; }
        public DateTime? DataDevolucao { get; set; }

        public int QuantidadeDias()
        {
            return (DataFim.Date - DataInicio.Date).Days;
        }

        public decimal CalcularValorTotal(decimal valorDiaria)
        {
            int dias = QuantidadeDias();

            if (dias < 1)
            {
                throw new RegraNegocioException("A data de fim deve ser posterior à data de início.");
            }

            ValorTotal = dias * valorDiaria;
            return ValorTotal;
        }

        public void Validar(int idFuncionario, DateTime dataValidacao)
        {
            ExigirStatus(StatusPedido.Pendente, "validado");

            IdFuncionarioValidador = idFuncionario;
            DataValidacao = dataValidacao;
            Status = StatusPedido.Validado;
        }

        public void Liberar(DateTime dataLiberacao)
        {
            ExigirStatus(StatusPedido.Validado, "liberado");

            DataLiberacao = dataLiberacao;
            Status = StatusPedido.EmAndamento;
        }

        public void Finalizar(DateTime dataDevolucao)
        {
            ExigirStatus(StatusPedido.EmAndamento, "finalizado");

            DataDevolucao = dataDevolucao;
            Status = StatusPedido.Finalizado;
        }

        public void Cancelar()
        {
            if (Status != StatusPedido.Pendente && Status != StatusPedido.Validado)
            {
                throw new RegraNegocioException(
                    $"O pedido {IdPedido} está {Status} e não pode ser cancelado.");
            }

            Status = StatusPedido.Cancelado;
        }

        private void ExigirStatus(StatusPedido esperado, string acao)
        {
            if (Status != esperado)
            {
                throw new RegraNegocioException(
                    $"O pedido {IdPedido} está {Status} e não pode ser {acao}.");
            }
        }
    }
}
