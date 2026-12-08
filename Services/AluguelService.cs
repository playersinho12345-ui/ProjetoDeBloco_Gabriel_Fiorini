using RimacAutomobill.Enums;
using RimacAutomobill.Exceptions;
using RimacAutomobill.Models;
using RimacAutomobill.Utilitarios;

namespace RimacAutomobill.Services
{
    // Casos de uso do Cliente (UC01 a UC04) e do Operador (UC05 a UC07).
    public class AluguelService
    {
        private readonly RepositorioDados _repositorio;
        private readonly IGatewayPagamento _gateway;

        public AluguelService(RepositorioDados repositorio, IGatewayPagamento gateway)
        {
            _repositorio = repositorio;
            _gateway = gateway;
        }

        // Apoio às telas: carro por id
        public Carro BuscarCarro(int idCarro)
        {
            return ObterCarro(_repositorio.LerCarros(), idCarro);
        }

        // Apoio às telas: pedidos com nome do cliente, descrição do carro e pagamento
        public List<PedidoDetalhe> ListarPedidos()
        {
            List<Cliente> clientes = _repositorio.LerClientes();
            List<Carro> carros = _repositorio.LerCarros();
            List<Pagamento> pagamentos = _repositorio.LerPagamentos();

            List<PedidoDetalhe> detalhes = new();

            foreach (PedidoAluguel pedido in _repositorio.LerPedidos().OrderByDescending(p => p.IdPedido))
            {
                Cliente? cliente = clientes.FirstOrDefault(c => c.IdCliente == pedido.IdCliente);
                Carro? carro = carros.FirstOrDefault(c => c.IdCarro == pedido.IdCarro);
                Pagamento? pagamento = pagamentos.FirstOrDefault(g => g.IdPedido == pedido.IdPedido);

                string nomeCliente = cliente != null ? cliente.Nome : "(cliente removido)";
                string descricaoCarro = carro != null
                    ? $"{carro.Marca} {carro.Modelo} ({carro.Placa})"
                    : "(carro removido)";

                detalhes.Add(new PedidoDetalhe(pedido, nomeCliente, descricaoCarro, pagamento));
            }

            return detalhes;
        }

        // UC04 - Buscar Veículos
        public List<Carro> BuscarVeiculos(string? modelo, decimal? valorMaximo)
        {
            IEnumerable<Carro> resultado = _repositorio.LerCarros()
                .Where(carro => carro.EstaDisponivel());

            if (!string.IsNullOrWhiteSpace(modelo))
            {
                string termo = modelo.Trim();
                resultado = resultado.Where(carro =>
                    carro.Modelo.Contains(termo, StringComparison.OrdinalIgnoreCase));
            }

            if (valorMaximo.HasValue)
            {
                resultado = resultado.Where(carro => carro.ValorDiaria <= valorMaximo.Value);
            }

            return resultado.ToList();
        }

        // UC02 - Calcular Preço do Aluguel
        public decimal CalcularPreco(int idCarro, DateTime inicio, DateTime fim)
        {
            Carro carro = ObterCarro(_repositorio.LerCarros(), idCarro);

            PedidoAluguel simulacao = new()
            {
                DataInicio = inicio,
                DataFim = fim
            };

            return simulacao.CalcularValorTotal(carro.ValorDiaria);
        }

        // UC01 - Registrar Pedido
        public PedidoAluguel RegistrarPedido(
            Cliente dadosCliente,
            string localRetirada,
            int idCarro,
            DateTime inicio,
            DateTime fim)
        {
            if (!dadosCliente.CpfValido())
            {
                throw new RegraNegocioException("CPF inválido.");
            }

            if (string.IsNullOrWhiteSpace(dadosCliente.Nome) ||
                string.IsNullOrWhiteSpace(dadosCliente.CNH))
            {
                throw new RegraNegocioException("Nome e CNH são obrigatórios.");
            }

            if (string.IsNullOrWhiteSpace(localRetirada))
            {
                throw new RegraNegocioException("Informe o local de retirada.");
            }

            if (inicio.Date < DateTime.Today)
            {
                throw new RegraNegocioException("A data de início não pode estar no passado.");
            }

            List<Carro> carros = _repositorio.LerCarros();
            Carro carro = ObterCarro(carros, idCarro);

            if (!carro.EstaDisponivel())
            {
                throw new RegraNegocioException("O carro escolhido não está disponível.");
            }

            List<PedidoAluguel> pedidos = _repositorio.LerPedidos();

            if (HaConflito(pedidos, idCarro, inicio, fim, null))
            {
                throw new RegraNegocioException("O carro já está reservado nesse período.");
            }

            Cliente cliente = ObterOuCriarCliente(dadosCliente);

            PedidoAluguel pedido = new()
            {
                IdPedido = RepositorioDados.ProximoId(pedidos.Select(p => p.IdPedido)),
                IdCliente = cliente.IdCliente,
                IdCarro = idCarro,
                DataPedido = DateTime.Now,
                DataInicio = inicio,
                DataFim = fim,
                LocalRetirada = localRetirada.Trim(),
                Status = StatusPedido.Pendente
            };

            pedido.CalcularValorTotal(carro.ValorDiaria);

            pedidos.Add(pedido);
            _repositorio.SalvarPedidos(pedidos);

            return pedido;
        }

        // UC03 - Finalizar Pedido (pagamento via gateway)
        public Pagamento FinalizarPedido(int idPedido, FormaPagamento forma)
        {
            List<PedidoAluguel> pedidos = _repositorio.LerPedidos();
            PedidoAluguel pedido = ObterPedido(pedidos, idPedido);

            if (pedido.Status != StatusPedido.Pendente && pedido.Status != StatusPedido.Validado)
            {
                throw new RegraNegocioException(
                    $"O pedido {idPedido} está {pedido.Status} e não aceita pagamento.");
            }

            List<Pagamento> pagamentos = _repositorio.LerPagamentos();
            Pagamento? pagamento = pagamentos.FirstOrDefault(p => p.IdPedido == idPedido);

            if (pagamento != null && pagamento.Status == StatusPagamento.Aprovado)
            {
                throw new RegraNegocioException("Este pedido já foi pago.");
            }

            if (pagamento == null)
            {
                pagamento = new Pagamento
                {
                    IdPagamento = RepositorioDados.ProximoId(pagamentos.Select(p => p.IdPagamento)),
                    IdPedido = idPedido,
                    Valor = pedido.ValorTotal
                };

                pagamentos.Add(pagamento);
            }

            pagamento.FormaPagamento = forma;
            pagamento.Status = StatusPagamento.Pendente;
            pagamento.DataPagamento = null;

            ResultadoGateway resultado;

            try
            {
                resultado = _gateway.Processar(pagamento.Valor, forma);
            }
            catch (Exception)
            {
                _repositorio.SalvarPagamentos(pagamentos);
                throw new RegraNegocioException(
                    "Gateway indisponível. O pagamento permanece pendente.");
            }

            if (resultado.Aprovado)
            {
                pagamento.Aprovar(resultado.IdTransacao, DateTime.Now);
            }
            else
            {
                pagamento.Recusar(resultado.IdTransacao);
            }

            _repositorio.SalvarPagamentos(pagamentos);

            return pagamento;
        }

        // UC05 - Validar Pedido
        public PedidoAluguel ValidarPedido(int idPedido, int idOperador)
        {
            ExigirOperadorAtivo(idOperador);

            List<PedidoAluguel> pedidos = _repositorio.LerPedidos();
            PedidoAluguel pedido = ObterPedido(pedidos, idPedido);
            Carro carro = ObterCarro(_repositorio.LerCarros(), pedido.IdCarro);

            if (!carro.EstaDisponivel() ||
                HaConflito(pedidos, pedido.IdCarro, pedido.DataInicio, pedido.DataFim, pedido.IdPedido))
            {
                throw new RegraNegocioException("Carro indisponível para o período do pedido.");
            }

            pedido.Validar(idOperador, DateTime.Now);
            _repositorio.SalvarPedidos(pedidos);

            return pedido;
        }

        // UC05 (fluxo alternativo) - rejeitar pedido na conferência
        public PedidoAluguel RejeitarPedido(int idPedido, int idOperador)
        {
            ExigirOperadorAtivo(idOperador);

            List<PedidoAluguel> pedidos = _repositorio.LerPedidos();
            PedidoAluguel pedido = ObterPedido(pedidos, idPedido);

            pedido.Cancelar();
            _repositorio.SalvarPedidos(pedidos);

            return pedido;
        }

        // UC06 - Liberar Veículo
        public PedidoAluguel LiberarVeiculo(int idPedido)
        {
            List<PedidoAluguel> pedidos = _repositorio.LerPedidos();
            PedidoAluguel pedido = ObterPedido(pedidos, idPedido);

            if (pedido.Status != StatusPedido.Validado)
            {
                throw new RegraNegocioException(
                    $"Só é possível liberar pedidos validados (status atual: {pedido.Status}).");
            }

            Pagamento? pagamento = _repositorio.LerPagamentos()
                .FirstOrDefault(p => p.IdPedido == idPedido);

            if (pagamento == null || pagamento.Status != StatusPagamento.Aprovado)
            {
                throw new RegraNegocioException("O pagamento do pedido ainda não foi aprovado.");
            }

            List<Carro> carros = _repositorio.LerCarros();
            Carro carro = ObterCarro(carros, pedido.IdCarro);

            if (!carro.EstaDisponivel())
            {
                throw new RegraNegocioException("O carro do pedido não está disponível.");
            }

            pedido.Liberar(DateTime.Now);
            carro.AlterarSituacao(SituacaoCarro.Alugado);

            _repositorio.SalvarPedidos(pedidos);
            _repositorio.SalvarCarros(carros);

            return pedido;
        }

        // UC07 - Atualizar Status do Aluguel (devolução ou cancelamento)
        public PedidoAluguel AtualizarStatus(int idPedido, StatusPedido novoStatus)
        {
            List<PedidoAluguel> pedidos = _repositorio.LerPedidos();
            PedidoAluguel pedido = ObterPedido(pedidos, idPedido);

            switch (novoStatus)
            {
                case StatusPedido.Cancelado:
                    pedido.Cancelar();
                    break;

                case StatusPedido.Finalizado:
                    List<Carro> carros = _repositorio.LerCarros();
                    Carro carro = ObterCarro(carros, pedido.IdCarro);

                    pedido.Finalizar(DateTime.Now);
                    carro.AlterarSituacao(SituacaoCarro.Disponivel);

                    _repositorio.SalvarCarros(carros);
                    break;

                default:
                    throw new RegraNegocioException(
                        $"A transição para {novoStatus} não é permitida nesta operação.");
            }

            _repositorio.SalvarPedidos(pedidos);

            return pedido;
        }

        // UC07 (fluxo alternativo) - Atualizar situação do veículo
        public Carro AtualizarSituacaoCarro(int idCarro, SituacaoCarro novaSituacao)
        {
            List<Carro> carros = _repositorio.LerCarros();
            Carro carro = ObterCarro(carros, idCarro);

            if (carro.Situacao == SituacaoCarro.Alugado || novaSituacao == SituacaoCarro.Alugado)
            {
                throw new RegraNegocioException(
                    "A situação Alugado é controlada pela liberação e devolução do pedido.");
            }

            carro.AlterarSituacao(novaSituacao);
            _repositorio.SalvarCarros(carros);

            return carro;
        }

        private Cliente ObterOuCriarCliente(Cliente dados)
        {
            string cpf = ValidadorCpf.Normalizar(dados.CPF);
            List<Cliente> clientes = _repositorio.LerClientes();
            Cliente? existente = clientes.FirstOrDefault(c => c.CPF == cpf);

            if (existente == null)
            {
                existente = new Cliente
                {
                    IdCliente = RepositorioDados.ProximoId(clientes.Select(c => c.IdCliente)),
                    Nome = dados.Nome.Trim(),
                    CPF = cpf,
                    DataRegistro = DateTime.Now,
                    Telefone = dados.Telefone,
                    Email = dados.Email,
                    CNH = dados.CNH
                };

                clientes.Add(existente);
            }
            else
            {
                existente.Telefone = dados.Telefone;
                existente.Email = dados.Email;
                existente.CNH = dados.CNH;
            }

            _repositorio.SalvarClientes(clientes);

            return existente;
        }

        private void ExigirOperadorAtivo(int idOperador)
        {
            Funcionario? funcionario = _repositorio.LerFuncionarios()
                .FirstOrDefault(f => f.IdFuncionario == idOperador && f.Ativo);

            if (funcionario is not Operador)
            {
                throw new RegraNegocioException("Somente um operador ativo pode executar esta ação.");
            }
        }

        private static bool HaConflito(
            List<PedidoAluguel> pedidos,
            int idCarro,
            DateTime inicio,
            DateTime fim,
            int? idPedidoIgnorado)
        {
            return pedidos.Any(p =>
                p.IdCarro == idCarro &&
                p.IdPedido != idPedidoIgnorado &&
                (p.Status == StatusPedido.Validado || p.Status == StatusPedido.EmAndamento) &&
                inicio < p.DataFim &&
                fim > p.DataInicio);
        }

        private static Carro ObterCarro(List<Carro> carros, int idCarro)
        {
            return carros.FirstOrDefault(c => c.IdCarro == idCarro)
                ?? throw new RegraNegocioException($"Carro {idCarro} não encontrado.");
        }

        private static PedidoAluguel ObterPedido(List<PedidoAluguel> pedidos, int idPedido)
        {
            return pedidos.FirstOrDefault(p => p.IdPedido == idPedido)
                ?? throw new RegraNegocioException($"Pedido {idPedido} não encontrado.");
        }
    }
}
