using CupcakeStore.Models;
using Xunit;

namespace CupcakeStore.Tests;

public class LojaTests
{
    [Fact]
    public void CalcularSubtotalDoCarrinho()
    {
        var item = new ItemCarrinho
        {
            ProdutoId = 1,
            Nome = "Cupcake de Brigadeiro",
            Preco = 12.00m,
            Quantidade = 2
        };

        Assert.Equal(24.00m, item.Subtotal);
    }

    [Fact]
    public void CalcularTotalDoPedido()
    {
        var pedido = new Pedido();
        pedido.Itens.Add(new ItemPedido { Quantidade = 2, PrecoUnitario = 10.00m, Subtotal = 20.00m });
        pedido.Itens.Add(new ItemPedido { Quantidade = 1, PrecoUnitario = 14.00m, Subtotal = 14.00m });
        pedido.ValorTotal = pedido.Itens.Sum(x => x.Subtotal);

        Assert.Equal(34.00m, pedido.ValorTotal);
    }
}
