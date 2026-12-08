using Microsoft.AspNetCore.Mvc;
using RimacAutomobill.Enums;
using RimacAutomobill.Exceptions;
using RimacAutomobill.Models;
using RimacAutomobill.Services;

namespace RimacAutomobill.Pages
{
    public class AdminCarrosModel : PaginaBase
    {
        private readonly AdministracaoService _administracao;
        private readonly AluguelService _aluguel;

        public AdminCarrosModel(AdministracaoService administracao, AluguelService aluguel)
        {
            _administracao = administracao;
            _aluguel = aluguel;
        }

        protected override string[] PerfisPermitidos => new[] { "Administrador" };

        public List<Carro> Carros { get; set; } = new();

        [BindProperty] public string? Marca { get; set; }
        [BindProperty] public string? Modelo { get; set; }
        [BindProperty] public string? Placa { get; set; }
        [BindProperty] public int Ano { get; set; } = DateTime.Now.Year;
        [BindProperty] public int Km { get; set; }
        [BindProperty] public decimal Diaria { get; set; }

        public void OnGet()
        {
            Carros = _administracao.ListarCarros();
        }

        // UC08 - Cadastrar Veículo
        public IActionResult OnPostCadastrar()
        {
            try
            {
                Carro carro = _administracao.CadastrarCarro(
                    Marca ?? "", Modelo ?? "", Placa ?? "", Ano, Km, Diaria);

                Sucesso($"Veículo {carro.Marca} {carro.Modelo} ({carro.Placa}) cadastrado.");
                return RedirectToPage();
            }
            catch (RegraNegocioException ex)
            {
                Erro(ex.Message);
                Carros = _administracao.ListarCarros();
                return Page();
            }
        }

        // UC08 (fluxo alternativo) - Remover Veículo
        public IActionResult OnPostRemover(int id)
        {
            return Executar(() => _administracao.RemoverCarro(id), $"Veículo #{id} removido.");
        }

        // UC07 (fluxo alternativo) - situação do veículo (Disponivel ou Manutencao)
        public IActionResult OnPostSituacao(int id, SituacaoCarro situacao)
        {
            return Executar(
                () => _aluguel.AtualizarSituacaoCarro(id, situacao),
                $"Situação do veículo #{id} atualizada para {situacao}.");
        }
    }
}
