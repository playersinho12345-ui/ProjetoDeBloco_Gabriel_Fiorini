using System.Security.Cryptography;
using System.Text;
using RimacAutomobill.Utilitarios;

namespace RimacAutomobill.Models
{
    public class Funcionario
    {
        public int IdFuncionario { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public DateTime DataAdmissao { get; set; }

        public string Login { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;

        public bool CpfValido()
        {
            return ValidadorCpf.Validar(CPF);
        }

        public bool Autenticar(string login, string senha)
        {
            return Ativo
                && string.Equals(Login, login, StringComparison.OrdinalIgnoreCase)
                && string.Equals(SenhaHash, GerarHash(senha), StringComparison.OrdinalIgnoreCase);
        }

        public static string GerarHash(string senha)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(senha));
            return Convert.ToHexString(bytes);
        }
    }
}
