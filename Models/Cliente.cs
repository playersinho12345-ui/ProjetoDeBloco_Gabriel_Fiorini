using RimacAutomobill.Utilitarios;

namespace RimacAutomobill.Models
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public DateTime DataRegistro { get; set; }

        public string Telefone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CNH { get; set; } = string.Empty;

        public bool CpfValido()
        {
            return ValidadorCpf.Validar(CPF);
        }
    }
}
