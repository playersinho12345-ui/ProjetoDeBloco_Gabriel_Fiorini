using Microsoft.AspNetCore.Mvc;
using RimacAutomobill.Exceptions;
using RimacAutomobill.Models;
using RimacAutomobill.Services;

namespace RimacAutomobill.Pages
{
    public class AdminRelatorioModel : PaginaBase
    {
        private readonly AdministracaoService _administracao;

        public AdminRelatorioModel(AdministracaoService administracao)
        {
            _administracao = administracao;
        }

        protected override string[] PerfisPermitidos => new[] { "Administrador" };

        [BindProperty(SupportsGet = true)] public DateTime? Inicio { get; set; }
        [BindProperty(SupportsGet = true)] public DateTime? Fim { get; set; }

        public RelatorioFinanceiro? Relatorio { get; set; }

        public void OnGet()
        {
            DateTime hoje = DateTime.Today;
            Inicio ??= new DateTime(hoje.Year, hoje.Month, 1);
            Fim ??= hoje;

            try
            {
                Relatorio = _administracao.EmitirRelatorio(Inicio.Value, Fim.Value);
            }
            catch (RegraNegocioException ex)
            {
                Erro(ex.Message);
            }
        }
    }
}
