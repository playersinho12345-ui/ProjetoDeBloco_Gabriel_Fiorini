using RimacAutomobill.Models;

namespace RimacAutomobill.Services
{
    // Ponto único de acesso aos arquivos CSV usado pelos serviços de negócio.
    public class RepositorioDados
    {
        private readonly string _pasta;

        private readonly CarroCsvService _carros = new();
        private readonly ClienteCsvService _clientes = new();
        private readonly FuncionarioCsvService _funcionarios = new();
        private readonly PedidoAluguelCsvService _pedidos = new();
        private readonly PagamentoCsvService _pagamentos = new();

        public RepositorioDados(string pasta)
        {
            _pasta = pasta;
        }

        private string Caminho(string arquivo)
        {
            return Path.Combine(_pasta, arquivo);
        }

        public List<Carro> LerCarros() => _carros.Ler(Caminho("carros.csv"));
        public void SalvarCarros(List<Carro> lista) => _carros.Salvar(lista, Caminho("carros.csv"));

        public List<Cliente> LerClientes() => _clientes.Ler(Caminho("clientes.csv"));
        public void SalvarClientes(List<Cliente> lista) => _clientes.Salvar(lista, Caminho("clientes.csv"));

        public List<Funcionario> LerFuncionarios() => _funcionarios.Ler(Caminho("funcionarios.csv"));
        public void SalvarFuncionarios(List<Funcionario> lista) => _funcionarios.Salvar(lista, Caminho("funcionarios.csv"));

        public List<PedidoAluguel> LerPedidos() => _pedidos.Ler(Caminho("pedidos.csv"));
        public void SalvarPedidos(List<PedidoAluguel> lista) => _pedidos.Salvar(lista, Caminho("pedidos.csv"));

        public List<Pagamento> LerPagamentos() => _pagamentos.Ler(Caminho("pagamentos.csv"));
        public void SalvarPagamentos(List<Pagamento> lista) => _pagamentos.Salvar(lista, Caminho("pagamentos.csv"));

        public static int ProximoId(IEnumerable<int> idsExistentes)
        {
            return idsExistentes.DefaultIfEmpty(0).Max() + 1;
        }
    }
}
