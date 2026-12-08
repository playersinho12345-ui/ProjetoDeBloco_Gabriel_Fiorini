using Microsoft.AspNetCore.Mvc;
using RimacAutomobill.Exceptions;
using RimacAutomobill.Models;
using RimacAutomobill.Services;

namespace RimacAutomobill.Pages
{
    public class AdminFuncionariosModel : PaginaBase
    {
        private readonly AdministracaoService _administracao;

        public AdminFuncionariosModel(AdministracaoService administracao)
        {
            _administracao = administracao;
        }

        protected override string[] PerfisPermitidos => new[] { "Administrador" };

        public List<Funcionario> Funcionarios { get; set; } = new();

        [BindProperty] public string? Nome { get; set; }
        [BindProperty] public string? Cpf { get; set; }
        [BindProperty] public string? Perfil { get; set; } = "Operador";
        [BindProperty] public string? Login { get; set; }
        [BindProperty] public string? Senha { get; set; }

        public void OnGet()
        {
            Funcionarios = _administracao.ListarFuncionarios();
        }

        // UC10 - cadastrar funcionário
        public IActionResult OnPostCadastrar()
        {
            try
            {
                Funcionario novo = _administracao.CadastrarFuncionario(
                    Nome ?? "", Cpf ?? "", Perfil ?? "", Login ?? "", Senha ?? "");

                Sucesso($"Funcionário {novo.Nome} cadastrado.");
                return RedirectToPage();
            }
            catch (RegraNegocioException ex)
            {
                Erro(ex.Message);
                Funcionarios = _administracao.ListarFuncionarios();
                return Page();
            }
        }

        // UC10 (fluxo alternativo) - desativar funcionário
        public IActionResult OnPostDesativar(int id)
        {
            return Executar(() => _administracao.DesativarFuncionario(id), $"Funcionário #{id} desativado.");
        }
    }
}
