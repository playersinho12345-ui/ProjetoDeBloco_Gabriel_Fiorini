using Microsoft.AspNetCore.Mvc;
using RimacAutomobill.Exceptions;
using RimacAutomobill.Models;
using RimacAutomobill.Services;

namespace RimacAutomobill.Pages
{
    public class PedidosNovoModel : PaginaBase
    {
        private readonly AluguelService _aluguel;

        public PedidosNovoModel(AluguelService aluguel)
        {
            _aluguel = aluguel;
        }

        [BindProperty(SupportsGet = true)]
        public int IdCarro { get; set; }

        public Carro? Carro { get; set; }

        [BindProperty] public string? Nome { get; set; }
        [BindProperty] public string? Cpf { get; set; }
        [BindProperty] public string? Telefone { get; set; }
        [BindProperty] public string? Email { get; set; }
        [BindProperty] public string? Cnh { get; set; }
        [BindProperty] public string? LocalRetirada { get; set; }
        [BindProperty] public DateTime DataInicio { get; set; }
        [BindProperty] public DateTime DataFim { get; set; }

        public decimal? PrecoSimulado { get; set; }
        public int? DiasSimulados { get; set; }

        public IActionResult OnGet()
        {
            if (!CarregarCarro())
            {
                return RedirectToPage("/Index");
            }

            DataInicio = DateTime.Today.AddDays(1);
            DataFim = DateTime.Today.AddDays(3);

            return Page();
        }

        // UC02 - Calcular Preço do Aluguel (simulação, não grava nada)
        public IActionResult OnPostSimular()
        {
            if (!CarregarCarro())
            {
                return RedirectToPage("/Index");
            }

            try
            {
                PrecoSimulado = _aluguel.CalcularPreco(IdCarro, DataInicio, DataFim);
                DiasSimulados = (DataFim.Date - DataInicio.Date).Days;
            }
            catch (RegraNegocioException ex)
            {
                Erro(ex.Message);
            }

            return Page();
        }

        // UC01 - Registrar Pedido
        public IActionResult OnPostRegistrar()
        {
            if (!CarregarCarro())
            {
                return RedirectToPage("/Index");
            }

            try
            {
                Cliente dados = new()
                {
                    Nome = Nome ?? "",
                    CPF = Cpf ?? "",
                    Telefone = Telefone ?? "",
                    Email = Email ?? "",
                    CNH = Cnh ?? ""
                };

                PedidoAluguel pedido = _aluguel.RegistrarPedido(
                    dados, LocalRetirada ?? "", IdCarro, DataInicio, DataFim);

                Sucesso($"Pedido #{pedido.IdPedido} registrado. Valor total: {Utilitarios.Formato.Brl(pedido.ValorTotal)}. Falta pagar e aguardar a validação.");
                return RedirectToPage("/Pedidos/Index");
            }
            catch (RegraNegocioException ex)
            {
                Erro(ex.Message);
                return Page();
            }
        }

        private bool CarregarCarro()
        {
            try
            {
                Carro = _aluguel.BuscarCarro(IdCarro);
                return true;
            }
            catch (RegraNegocioException ex)
            {
                Erro(ex.Message);
                return false;
            }
        }
    }
}
