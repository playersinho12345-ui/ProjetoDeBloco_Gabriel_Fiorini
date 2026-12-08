using RimacAutomobill.Enums;
using RimacAutomobill.Exceptions;
using RimacAutomobill.Models;
using RimacAutomobill.Utilitarios;

namespace RimacAutomobill.Services
{
    // Casos de uso do Administrador (UC08 a UC11) e autenticação (UC12).
    public class AdministracaoService
    {
        private readonly RepositorioDados _repositorio;

        public AdministracaoService(RepositorioDados repositorio)
        {
            _repositorio = repositorio;
        }

        // UC12 - Autenticar Funcionário
        public Funcionario Autenticar(string login, string senha)
        {
            Funcionario? funcionario = _repositorio.LerFuncionarios()
                .FirstOrDefault(f => string.Equals(f.Login, login, StringComparison.OrdinalIgnoreCase));

            if (funcionario != null && !funcionario.Ativo)
            {
                throw new RegraNegocioException("Funcionário inativo.");
            }

            if (funcionario == null || !funcionario.Autenticar(login, senha))
            {
                throw new RegraNegocioException("Login ou senha inválidos.");
            }

            return funcionario;
        }

        // UC08 - Cadastrar Veículo
        public Carro CadastrarCarro(
            string marca,
            string modelo,
            string placa,
            int anoFabricacao,
            int quilometragem,
            decimal valorDiaria)
        {
            ValidarDadosCarro(marca, modelo, placa, anoFabricacao, quilometragem, valorDiaria);

            string placaNormalizada = placa.Trim().ToUpperInvariant();
            List<Carro> carros = _repositorio.LerCarros();

            if (carros.Any(c => c.Placa.ToUpperInvariant() == placaNormalizada))
            {
                throw new RegraNegocioException($"Já existe um carro com a placa {placaNormalizada}.");
            }

            Carro carro = new()
            {
                IdCarro = RepositorioDados.ProximoId(carros.Select(c => c.IdCarro)),
                Marca = marca.Trim(),
                Modelo = modelo.Trim(),
                Placa = placaNormalizada,
                AnoFabricacao = anoFabricacao,
                Quilometragem = quilometragem,
                ValorDiaria = valorDiaria,
                Situacao = SituacaoCarro.Disponivel
            };

            carros.Add(carro);
            _repositorio.SalvarCarros(carros);

            return carro;
        }

        // UC08 (fluxo alternativo) - Editar veículo; inclui a alteração de preço (UC09)
        public Carro EditarCarro(
            int idCarro,
            string marca,
            string modelo,
            string placa,
            int anoFabricacao,
            int quilometragem,
            decimal valorDiaria)
        {
            ValidarDadosCarro(marca, modelo, placa, anoFabricacao, quilometragem, valorDiaria);

            string placaNormalizada = placa.Trim().ToUpperInvariant();
            List<Carro> carros = _repositorio.LerCarros();

            Carro carro = carros.FirstOrDefault(c => c.IdCarro == idCarro)
                ?? throw new RegraNegocioException($"Carro {idCarro} não encontrado.");

            if (carros.Any(c => c.IdCarro != idCarro && c.Placa.ToUpperInvariant() == placaNormalizada))
            {
                throw new RegraNegocioException($"Já existe um carro com a placa {placaNormalizada}.");
            }

            carro.Marca = marca.Trim();
            carro.Modelo = modelo.Trim();
            carro.Placa = placaNormalizada;
            carro.AnoFabricacao = anoFabricacao;
            carro.Quilometragem = quilometragem;
            carro.AlterarValorDiaria(valorDiaria);

            _repositorio.SalvarCarros(carros);

            return carro;
        }

        // UC08 (fluxo alternativo) - Remover veículo
        public void RemoverCarro(int idCarro)
        {
            List<Carro> carros = _repositorio.LerCarros();

            Carro carro = carros.FirstOrDefault(c => c.IdCarro == idCarro)
                ?? throw new RegraNegocioException($"Carro {idCarro} não encontrado.");

            bool temPedidoAberto = _repositorio.LerPedidos().Any(p =>
                p.IdCarro == idCarro &&
                (p.Status == StatusPedido.Pendente ||
                 p.Status == StatusPedido.Validado ||
                 p.Status == StatusPedido.EmAndamento));

            if (temPedidoAberto)
            {
                throw new RegraNegocioException(
                    "O carro tem pedidos em aberto (Pendente, Validado ou EmAndamento) e não pode ser removido.");
            }

            carros.Remove(carro);
            _repositorio.SalvarCarros(carros);
        }

        // UC08 (fluxo alternativo) - Listar veículos (todos, inclusive alugados e em manutenção)
        public List<Carro> ListarCarros()
        {
            return _repositorio.LerCarros();
        }

        private static void ValidarDadosCarro(
            string marca,
            string modelo,
            string placa,
            int anoFabricacao,
            int quilometragem,
            decimal valorDiaria)
        {
            if (string.IsNullOrWhiteSpace(marca) ||
                string.IsNullOrWhiteSpace(modelo) ||
                string.IsNullOrWhiteSpace(placa))
            {
                throw new RegraNegocioException("Marca, modelo e placa são obrigatórios.");
            }

            if (anoFabricacao < 1900 || anoFabricacao > DateTime.Now.Year + 1)
            {
                throw new RegraNegocioException("Ano de fabricação inválido.");
            }

            if (quilometragem < 0)
            {
                throw new RegraNegocioException("A quilometragem não pode ser negativa.");
            }

            if (valorDiaria <= 0)
            {
                throw new RegraNegocioException("O valor da diária deve ser maior que zero.");
            }
        }

        // UC09 - Gerenciar Preços
        public Carro AlterarPreco(int idCarro, decimal novoValorDiaria)
        {
            List<Carro> carros = _repositorio.LerCarros();

            Carro carro = carros.FirstOrDefault(c => c.IdCarro == idCarro)
                ?? throw new RegraNegocioException($"Carro {idCarro} não encontrado.");

            carro.AlterarValorDiaria(novoValorDiaria);
            _repositorio.SalvarCarros(carros);

            return carro;
        }

        // UC10 - Gerenciar Usuários
        public Funcionario CadastrarFuncionario(
            string nome,
            string cpf,
            string perfil,
            string login,
            string senha)
        {
            Funcionario novo = perfil.Trim().ToLowerInvariant() switch
            {
                "operador" => new Operador(),
                "administrador" => new Administrador(),
                _ => throw new RegraNegocioException("Perfil inválido. Use Operador ou Administrador.")
            };

            novo.Nome = nome.Trim();
            novo.CPF = ValidadorCpf.Normalizar(cpf);
            novo.Login = login.Trim();

            if (string.IsNullOrWhiteSpace(novo.Nome) || string.IsNullOrWhiteSpace(novo.Login))
            {
                throw new RegraNegocioException("Nome e login são obrigatórios.");
            }

            if (!novo.CpfValido())
            {
                throw new RegraNegocioException("CPF inválido.");
            }

            if (senha.Length < 6)
            {
                throw new RegraNegocioException("A senha deve ter pelo menos 6 caracteres.");
            }

            List<Funcionario> funcionarios = _repositorio.LerFuncionarios();

            if (funcionarios.Any(f => string.Equals(f.Login, novo.Login, StringComparison.OrdinalIgnoreCase)))
            {
                throw new RegraNegocioException("Já existe um funcionário com esse login.");
            }

            novo.IdFuncionario = RepositorioDados.ProximoId(funcionarios.Select(f => f.IdFuncionario));
            novo.DataAdmissao = DateTime.Now;
            novo.SenhaHash = Funcionario.GerarHash(senha);
            novo.Ativo = true;

            funcionarios.Add(novo);
            _repositorio.SalvarFuncionarios(funcionarios);

            return novo;
        }

        // UC10 (fluxo alternativo) - desativar funcionário
        public void DesativarFuncionario(int idFuncionario)
        {
            List<Funcionario> funcionarios = _repositorio.LerFuncionarios();

            Funcionario funcionario = funcionarios.FirstOrDefault(f => f.IdFuncionario == idFuncionario)
                ?? throw new RegraNegocioException($"Funcionário {idFuncionario} não encontrado.");

            bool ultimoAdministrador = funcionario is Administrador &&
                funcionarios.Count(f => f is Administrador && f.Ativo) == 1;

            if (ultimoAdministrador)
            {
                throw new RegraNegocioException("Não é possível desativar o único administrador ativo.");
            }

            funcionario.Ativo = false;
            _repositorio.SalvarFuncionarios(funcionarios);
        }

        // UC10 (fluxo alternativo) - listar funcionários
        public List<Funcionario> ListarFuncionarios()
        {
            return _repositorio.LerFuncionarios();
        }

        // UC11 - Emitir Relatório Financeiro
        public RelatorioFinanceiro EmitirRelatorio(DateTime inicio, DateTime fim)
        {
            if (fim.Date < inicio.Date)
            {
                throw new RegraNegocioException("O fim do período deve ser igual ou posterior ao início.");
            }

            HashSet<int> idsPedidos = _repositorio.LerPedidos()
                .Where(p => p.DataPedido.Date >= inicio.Date && p.DataPedido.Date <= fim.Date)
                .Select(p => p.IdPedido)
                .ToHashSet();

            List<Pagamento> pagamentos = _repositorio.LerPagamentos()
                .Where(p => idsPedidos.Contains(p.IdPedido))
                .ToList();

            return new RelatorioFinanceiro(
                inicio,
                fim,
                idsPedidos.Count,
                SomarPorStatus(pagamentos, StatusPagamento.Aprovado),
                SomarPorStatus(pagamentos, StatusPagamento.Pendente),
                SomarPorStatus(pagamentos, StatusPagamento.Recusado));
        }

        private static decimal SomarPorStatus(List<Pagamento> pagamentos, StatusPagamento status)
        {
            return pagamentos.Where(p => p.Status == status).Sum(p => p.Valor);
        }
    }
}
