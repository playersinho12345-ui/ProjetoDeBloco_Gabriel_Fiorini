using Microsoft.AspNetCore.Mvc;
using RimacAutomobill.Exceptions;
using RimacAutomobill.Models;
using RimacAutomobill.Services;

namespace RimacAutomobill.Pages
{
    public class AdminCarroEditarModel : PaginaBase
    {
        private readonly AdministracaoService _administracao;

        public AdminCarroEditarModel(AdministracaoService administracao)
        {
            _administracao = administracao;
        }

        protected override string[] PerfisPermitidos => new[] { "Administrador" };

        [BindProperty(SupportsGet = true)] public int Id { get; set; }

        [BindProperty] public string? Marca { get; set; }
        [BindProperty] public string? Modelo { get; set; }
        [BindProperty] public string? Placa { get; set; }
        [BindProperty] public int Ano { get; set; }
        [BindProperty] public int Km { get; set; }
        [BindProperty] public decimal Diaria { get; set; }

        public IActionResult OnGet()
        {
            Carro? carro = _administracao.ListarCarros().FirstOrDefault(c => c.IdCarro == Id);

            if (carro == null)
            {
                Erro($"Carro {Id} não encontrado.");
                return RedirectToPage("/Admin/Carros");
            }

            Marca = carro.Marca;
            Modelo = carro.Modelo;
            Placa = carro.Placa;
            Ano = carro.AnoFabricacao;
            Km = carro.Quilometragem;
            Diaria = carro.ValorDiaria;

            return Page();
        }

        public IActionResult OnPost()
        {
            try
            {
                _administracao.EditarCarro(Id, Marca ?? "", Modelo ?? "", Placa ?? "", Ano, Km, Diaria);
                Sucesso($"Veículo #{Id} atualizado.");
                return RedirectToPage("/Admin/Carros");
            }
            catch (RegraNegocioException ex)
            {
                Erro(ex.Message);
                return Page();
            }
        }
    }
}
