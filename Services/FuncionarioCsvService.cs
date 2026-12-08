using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using RimacAutomobill.Models;

namespace RimacAutomobill.Services
{
    public class FuncionarioCsvService
    {
        public void Salvar(List<Funcionario> funcionarios, string caminhoArquivo)
        {
            List<string> linhas = new()
            {
                "IdFuncionario,Nome,CPF,DataAdmissao,Perfil,Login,SenhaHash,Ativo"
            };

            foreach (Funcionario funcionario in funcionarios)
            {
                string perfil = funcionario is Administrador ? "Administrador" : "Operador";

                string linha =
                    $"{funcionario.IdFuncionario}," +
                    $"{CsvTexto.Limpar(funcionario.Nome)}," +
                    $"{funcionario.CPF}," +
                    $"{funcionario.DataAdmissao.ToString("O", CultureInfo.InvariantCulture)}," +
                    $"{perfil}," +
                    $"{CsvTexto.Limpar(funcionario.Login)}," +
                    $"{funcionario.SenhaHash}," +
                    $"{funcionario.Ativo}";

                linhas.Add(linha);
            }

            File.WriteAllLines(caminhoArquivo, linhas);
        }

        public List<Funcionario> Ler(string caminhoArquivo)
        {
            List<Funcionario> funcionarios = new();

            if (!File.Exists(caminhoArquivo))
            {
                return funcionarios;
            }

            string[] linhas = File.ReadAllLines(caminhoArquivo);

            for (int i = 1; i < linhas.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(linhas[i]))
                {
                    continue;
                }

                string[] dados = linhas[i].Split(',');

                Funcionario funcionario = dados[4] == "Administrador"
                    ? new Administrador()
                    : new Operador();

                funcionario.IdFuncionario = int.Parse(dados[0]);
                funcionario.Nome = dados[1];
                funcionario.CPF = dados[2];
                funcionario.DataAdmissao = DateTime.Parse(
                    dados[3],
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind);
                funcionario.Login = dados[5];
                funcionario.SenhaHash = dados[6];
                funcionario.Ativo = bool.Parse(dados[7]);

                funcionarios.Add(funcionario);
            }

            return funcionarios;
        }
    }
}
