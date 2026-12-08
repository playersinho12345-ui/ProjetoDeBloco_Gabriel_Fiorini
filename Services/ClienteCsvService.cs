using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using RimacAutomobill.Models;

namespace RimacAutomobill.Services
{
    public class ClienteCsvService
    {
        public void Salvar(List<Cliente> clientes, string caminhoArquivo)
        {
            List<string> linhas = new()
            {
                "IdCliente,Nome,CPF,DataRegistro,Telefone,Email,CNH"
            };

            foreach (Cliente cliente in clientes)
            {
                string linha =
                    $"{cliente.IdCliente}," +
                    $"{CsvTexto.Limpar(cliente.Nome)}," +
                    $"{cliente.CPF}," +
                    $"{cliente.DataRegistro.ToString("O", CultureInfo.InvariantCulture)}," +
                    $"{CsvTexto.Limpar(cliente.Telefone)}," +
                    $"{CsvTexto.Limpar(cliente.Email)}," +
                    $"{CsvTexto.Limpar(cliente.CNH)}";

                linhas.Add(linha);
            }

            File.WriteAllLines(caminhoArquivo, linhas);
        }

        public List<Cliente> Ler(string caminhoArquivo)
        {
            List<Cliente> clientes = new();

            if (!File.Exists(caminhoArquivo))
            {
                return clientes;
            }

            string[] linhas = File.ReadAllLines(caminhoArquivo);

            for (int i = 1; i < linhas.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(linhas[i]))
                {
                    continue;
                }

                string[] dados = linhas[i].Split(',');

                Cliente cliente = new()
                {
                    IdCliente = int.Parse(dados[0]),
                    Nome = dados[1],
                    CPF = dados[2],
                    DataRegistro = DateTime.Parse(
                        dados[3],
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.RoundtripKind
                    ),
                    Telefone = dados[4],
                    Email = dados[5],
                    CNH = dados[6]
                };

                clientes.Add(cliente);
            }

            return clientes;
        }
    }
}
