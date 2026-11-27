namespace CupcakeStore.Models;

public class Pedido
{
    public int Id { get; set; }
    public DateTime DataPedido { get; set; }
    public string Status { get; set; }
    public decimal ValorTotal { get; set; }
    public string FormaPagamento { get; set; }
    public string EnderecoEntrega { get; set; }
    public int ClienteId { get; set; }
    public List<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
}

public class ItemPedido
{
    public int Id { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public int PedidoId { get; set; }
    public int ProdutoId { get; set; }
    public Produto Produto { get; set; }
}

public class ItemCarrinho
{
    public int ProdutoId { get; set; }
    public string Nome { get; set; }
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
    public decimal Subtotal => Preco * Quantidade;
}
