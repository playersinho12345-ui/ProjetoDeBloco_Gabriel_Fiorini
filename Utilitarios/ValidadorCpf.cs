namespace RimacAutomobill.Utilitarios
{
    public static class ValidadorCpf
    {
        public static string Normalizar(string? cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
            {
                return string.Empty;
            }

            return new string(cpf.Where(char.IsDigit).ToArray());
        }

        public static bool Validar(string? cpf)
        {
            string digitos = Normalizar(cpf);

            if (digitos.Length != 11 || digitos.Distinct().Count() == 1)
            {
                return false;
            }

            for (int posicao = 9; posicao < 11; posicao++)
            {
                int soma = 0;

                for (int i = 0; i < posicao; i++)
                {
                    soma += (digitos[i] - '0') * (posicao + 1 - i);
                }

                int digitoVerificador = (soma * 10) % 11;

                if (digitoVerificador == 10)
                {
                    digitoVerificador = 0;
                }

                if (digitoVerificador != digitos[posicao] - '0')
                {
                    return false;
                }
            }

            return true;
        }
    }
}
