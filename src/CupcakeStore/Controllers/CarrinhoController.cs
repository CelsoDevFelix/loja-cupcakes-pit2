using System.Text.Json;
using CupcakeStore.Data;
using CupcakeStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace CupcakeStore.Controllers;

public class CarrinhoController : Controller
{
    private readonly AppDbContext _db;

    public CarrinhoController(AppDbContext db)
    {
        _db = db;
    }

    private List<ItemCarrinho> PegarCarrinho()
    {
        var texto = HttpContext.Session.GetString("carrinho");
        if (string.IsNullOrEmpty(texto)) return new List<ItemCarrinho>();
        return JsonSerializer.Deserialize<List<ItemCarrinho>>(texto);
    }

    private void SalvarCarrinho(List<ItemCarrinho> lista)
    {
        HttpContext.Session.SetString("carrinho", JsonSerializer.Serialize(lista));
    }

    public IActionResult Index()
    {
        return View(PegarCarrinho());
    }

    [HttpPost]
    public IActionResult Adicionar(int produtoId)
    {
        var prod = _db.Produtos.Find(produtoId);
        if (prod == null) return RedirectToAction("Index", "Home");

        var carrinho = PegarCarrinho();
        var item = carrinho.FirstOrDefault(x => x.ProdutoId == produtoId);
        if (item == null)
        {
            carrinho.Add(new ItemCarrinho
            {
                ProdutoId = prod.Id,
                Nome = prod.Nome,
                Preco = prod.Preco,
                Quantidade = 1
            });
        }
        else
        {
            item.Quantidade += 1;
        }

        SalvarCarrinho(carrinho);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Alterar(int produtoId, int quantidade)
    {
        var carrinho = PegarCarrinho();
        var item = carrinho.FirstOrDefault(x => x.ProdutoId == produtoId);
        if (item != null)
        {
            if (quantidade <= 0)
                carrinho.Remove(item);
            else
            {
                var prod = _db.Produtos.Find(produtoId);
                if (prod != null && quantidade > prod.Estoque) { TempData["Erro"] = "Limite de estoque atingido: " + prod.Estoque; item.Quantidade = prod.Estoque; } else { item.Quantidade = quantidade; }
            }
        }
        SalvarCarrinho(carrinho);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Remover(int produtoId)
    {
        var carrinho = PegarCarrinho();
        carrinho.RemoveAll(x => x.ProdutoId == produtoId);
        SalvarCarrinho(carrinho);
        return RedirectToAction("Index");
    }
}
