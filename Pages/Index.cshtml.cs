using Microsoft.AspNetCore.Mvc;
using RimacAutomobill.Models;
using RimacAutomobill.Services;

namespace RimacAutomobill.Pages
{
    public class IndexModel : PaginaBase
    {
        private readonly AluguelService _aluguel;

        public IndexModel(AluguelService aluguel)
        {
            _aluguel = aluguel;
        }

        [BindProperty(SupportsGet = true)]
        public string? Modelo { get; set; }

        [BindProperty(SupportsGet = true)]
        public decimal? ValorMaximo { get; set; }

        public List<Carro> Carros { get; set; } = new();

        public void OnGet()
        {
            Carros = _aluguel.BuscarVeiculos(Modelo, ValorMaximo);
        }
    }
}
