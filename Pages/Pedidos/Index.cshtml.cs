using Microsoft.AspNetCore.Mvc;
using RimacAutomobill.Enums;
using RimacAutomobill.Exceptions;
using RimacAutomobill.Models;
using RimacAutomobill.Services;

namespace RimacAutomobill.Pages
{
    public class PedidosIndexModel : PaginaBase
    {
        private readonly AluguelService _aluguel;

        public PedidosIndexModel(AluguelService aluguel)
        {
            _aluguel = aluguel;
        }

        public List<PedidoDetalhe> Pedidos { get; set; } = new();

        public void OnGet()
        {
            Pedidos = _aluguel.ListarPedidos();
        }

        // UC03 - Finalizar Pedido (pagamento)
        public IActionResult OnPostPagar(int id, FormaPagamento forma)
        {
            try
            {
                Pagamento pagamento = _aluguel.FinalizarPedido(id, forma);

                if (pagamento.Status == StatusPagamento.Aprovado)
                {
                    Sucesso($"Pagamento do pedido #{id} aprovado. Transação {pagamento.IdTransacao}.");
                }
                else
                {
                    Erro($"Pagamento do pedido #{id} recusado. Tente novamente.");
                }
            }
            catch (RegraNegocioException ex)
            {
                Erro(ex.Message);
            }

            return RedirectToPage();
        }

        // UC05 - Validar Pedido
        public IActionResult OnPostValidar(int id)
        {
            return Executar(
                () => _aluguel.ValidarPedido(id, IdFuncionarioLogado!.Value),
                $"Pedido #{id} validado.",
                "Operador");
        }

        // UC05 (fluxo alternativo) - Rejeitar Pedido
        public IActionResult OnPostRejeitar(int id)
        {
            return Executar(
                () => _aluguel.RejeitarPedido(id, IdFuncionarioLogado!.Value),
                $"Pedido #{id} rejeitado (cancelado).",
                "Operador");
        }

        // UC06 - Liberar Veículo
        public IActionResult OnPostLiberar(int id)
        {
            return Executar(
                () => _aluguel.LiberarVeiculo(id),
                $"Veículo do pedido #{id} liberado ao cliente.",
                "Operador");
        }

        // UC07 - Atualizar Status do Aluguel (devolução)
        public IActionResult OnPostDevolver(int id)
        {
            return Executar(
                () => _aluguel.AtualizarStatus(id, StatusPedido.Finalizado),
                $"Pedido #{id} finalizado. Veículo devolvido e disponível.",
                "Operador");
        }

        // UC07 - Atualizar Status do Aluguel (cancelamento)
        public IActionResult OnPostCancelar(int id)
        {
            return Executar(
                () => _aluguel.AtualizarStatus(id, StatusPedido.Cancelado),
                $"Pedido #{id} cancelado.",
                "Operador");
        }
    }
}
