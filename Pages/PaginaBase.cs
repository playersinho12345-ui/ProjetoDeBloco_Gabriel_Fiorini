using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RimacAutomobill.Exceptions;
using RimacAutomobill.Models;

namespace RimacAutomobill.Pages
{
    // Base das páginas: login por sessão, controle de perfil e mensagens de sucesso/erro.
    public abstract class PaginaBase : PageModel
    {
        private const string ChaveId = "IdFuncionario";
        private const string ChavePerfil = "Perfil";
        private const string ChaveNome = "NomeFuncionario";

        public int? IdFuncionarioLogado => HttpContext.Session.GetInt32(ChaveId);
        public string? PerfilLogado => HttpContext.Session.GetString(ChavePerfil);
        public bool EhOperador => PerfilLogado == "Operador";
        public bool EhAdministrador => PerfilLogado == "Administrador";

        // Perfis que podem abrir a página; vazio = página pública.
        protected virtual string[] PerfisPermitidos => Array.Empty<string>();

        public override void OnPageHandlerExecuting(PageHandlerExecutingContext context)
        {
            string? perfil = PerfilLogado;

            if (PerfisPermitidos.Length > 0 && (perfil == null || !PerfisPermitidos.Contains(perfil)))
            {
                if (perfil == null)
                {
                    Erro("Faça login para continuar.");
                    context.Result = RedirectToPage("/Login");
                }
                else
                {
                    Erro("Acesso restrito ao perfil " + string.Join(" ou ", PerfisPermitidos) + ".");
                    context.Result = RedirectToPage("/Index");
                }
            }

            base.OnPageHandlerExecuting(context);
        }

        protected void Entrar(Funcionario funcionario)
        {
            HttpContext.Session.SetInt32(ChaveId, funcionario.IdFuncionario);
            HttpContext.Session.SetString(ChavePerfil, funcionario is Administrador ? "Administrador" : "Operador");
            HttpContext.Session.SetString(ChaveNome, funcionario.Nome);
        }

        protected void Sair()
        {
            HttpContext.Session.Clear();
        }

        protected void Sucesso(string mensagem)
        {
            TempData["Sucesso"] = mensagem;
        }

        protected void Erro(string mensagem)
        {
            TempData["Erro"] = mensagem;
        }

        // Executa uma ação de negócio, mostra a mensagem e volta para a própria página.
        protected IActionResult Executar(Action acao, string mensagemSucesso, string? perfilExigido = null)
        {
            if (perfilExigido != null && PerfilLogado != perfilExigido)
            {
                Erro($"Ação restrita ao perfil {perfilExigido}. Faça login.");
                return RedirectToPage();
            }

            try
            {
                acao();
                Sucesso(mensagemSucesso);
            }
            catch (RegraNegocioException ex)
            {
                Erro(ex.Message);
            }

            return RedirectToPage();
        }
    }
}
