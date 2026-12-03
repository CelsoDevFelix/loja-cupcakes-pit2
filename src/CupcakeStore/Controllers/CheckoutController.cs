using System.Text.Json;
using CupcakeStore.Data;
using CupcakeStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace CupcakeStore.Controllers;

public class CheckoutController : Controller
{
    private readonly AppDbContext _db;

    public CheckoutController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var id = HttpContext.Session.GetInt32("clienteId");
        if (id == null) return RedirectToAction("Login", "Conta");

        var cliente = _db.Clientes.Find(id.Value);
        return View(cliente);
    }

    [HttpPost]
    public IActionResult Finalizar(string enderecoEntrega, string formaPagamento)
    {
        var id = HttpContext.Session.GetInt32("clienteId");
        if (id == null) return RedirectToAction("Login", "Conta");

        var texto = HttpContext.Session.GetString("carrinho");
        var itens = string.IsNullOrEmpty(texto) ? new List<ItemCarrinho>() : JsonSerializer.Deserialize<List<ItemCarrinho>>(texto);

        if (itens.Count == 0) return RedirectToAction("Index", "Carrinho");

        foreach (var item in itens)
        {
            var prod = _db.Produtos.Find(item.ProdutoId);
            if (prod == null || prod.Estoque < item.Quantidade)
            {
                TempData["Erro"] = "Estoque insuficiente para " + item.Nome;
                return RedirectToAction("Index", "Carrinho");
            }
            prod.Estoque -= item.Quantidade;
        }

        var pedido = new Pedido
        {
            ClienteId = id.Value,
            DataPedido = DateTime.Now,
            Status = "Em preparo",
            FormaPagamento = formaPagamento,
            EnderecoEntrega = enderecoEntrega,
            ValorTotal = itens.Sum(x => x.Subtotal),
            Itens = itens.Select(x => new ItemPedido
            {
                ProdutoId = x.ProdutoId,
                Quantidade = x.Quantidade,
                PrecoUnitario = x.Preco,
                Subtotal = x.Subtotal
            }).ToList()
        };

        _db.Pedidos.Add(pedido);
        _db.SaveChanges();
        HttpContext.Session.Remove("carrinho");

        return RedirectToAction("Confirmacao", new { id = pedido.Id });
    }

    public IActionResult Confirmacao(int id)
    {
        var pedido = _db.Pedidos.Find(id);
        return View(pedido);
    }
}
