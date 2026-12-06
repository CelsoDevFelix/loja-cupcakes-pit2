using CupcakeStore.Data;
using Microsoft.AspNetCore.Mvc;

namespace CupcakeStore.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index(string busca, string sabor, string tamanho, string ocasiao)
    {
        var lista = _db.Produtos.Where(p => p.Ativo).ToList();

        if (!string.IsNullOrEmpty(busca))
        {
            var termo = busca.Trim().ToLower();
            lista = lista.Where(p => p.Nome.ToLower().Contains(termo)).ToList();
        }
        if (!string.IsNullOrEmpty(sabor))
        {
            lista = lista.Where(p => p.Sabor == sabor).ToList();
        }
        if (!string.IsNullOrEmpty(tamanho))
        {
            lista = lista.Where(p => p.Tamanho == tamanho).ToList();
        }
        if (!string.IsNullOrEmpty(ocasiao))
        {
            lista = lista.Where(p => p.Ocasiao == ocasiao).ToList();
        }

        return View(lista);
    }

    public IActionResult Detalhes(int id)
    {
        var produto = _db.Produtos.FirstOrDefault(p => p.Id == id && p.Ativo);
        if (produto == null) return NotFound();
        return View(produto);
    }

    public IActionResult Personalizado()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Personalizado(string tema, int quantidade, string dataEvento)
    {
        ViewBag.Mensagem = "Pedido personalizado para " + tema + " (" + quantidade + " un.) enviado!";
        return View();
    }
}
