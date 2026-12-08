using RimacAutomobill.Enums;
using RimacAutomobill.Exceptions;

namespace RimacAutomobill.Models
{
    public class Carro
    {
        public int IdCarro { get; set; }
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int AnoFabricacao { get; set; }
        public int Quilometragem { get; set; }
        public decimal ValorDiaria { get; set; }

        public string Placa { get; set; } = string.Empty;
        public SituacaoCarro Situacao { get; set; } = SituacaoCarro.Disponivel;

        public bool EstaDisponivel()
        {
            return Situacao == SituacaoCarro.Disponivel;
        }

        public void AlterarSituacao(SituacaoCarro novaSituacao)
        {
            Situacao = novaSituacao;
        }

        public void AlterarValorDiaria(decimal novoValor)
        {
            if (novoValor <= 0)
            {
                throw new RegraNegocioException("O valor da diária deve ser maior que zero.");
            }

            ValorDiaria = novoValor;
        }
    }
}
