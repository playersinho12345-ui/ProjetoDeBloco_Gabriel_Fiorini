namespace RimacAutomobill.Models
{
    public record PedidoDetalhe(
        PedidoAluguel Pedido,
        string NomeCliente,
        string DescricaoCarro,
        Pagamento? Pagamento);
}
