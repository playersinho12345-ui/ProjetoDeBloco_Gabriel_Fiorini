using Microsoft.AspNetCore.Mvc;
using RimacAutomobill.Exceptions;
using RimacAutomobill.Models;
using RimacAutomobill.Services;

namespace RimacAutomobill.Pages
{
    public class LoginModel : PaginaBase
    {
        private readonly AdministracaoService _administracao;

        public LoginModel(AdministracaoService administracao)
        {
            _administracao = administracao;
        }

        [BindProperty]
        public string? Login { get; set; }

        [BindProperty]
        public string? Senha { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            try
            {
                Funcionario funcionario = _administracao.Autenticar(Login ?? "", Senha ?? "");
                Entrar(funcionario);
                Sucesso($"Bem-vindo, {funcionario.Nome}.");
                return RedirectToPage("/Index");
            }
            catch (RegraNegocioException ex)
            {
                Erro(ex.Message);
                return Page();
            }
        }

        public IActionResult OnPostSair()
        {
            Sair();
            return RedirectToPage("/Index");
        }
    }
}
