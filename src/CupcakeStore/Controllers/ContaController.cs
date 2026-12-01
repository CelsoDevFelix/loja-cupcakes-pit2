using CupcakeStore.Data;
using CupcakeStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CupcakeStore.Controllers;

public class ContaController : Controller
{
    private readonly AppDbContext _db;

    public ContaController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Cadastro() => View();

    [HttpPost]
    public IActionResult Cadastro(Cliente cliente)
    {
        if (_db.Clientes.Any(c => c.Email == cliente.Email))
        {
            ViewBag.Erro = "Email ja cadastrado!";
            return View(cliente);
        }

        _db.Clientes.Add(cliente);
        _db.SaveChanges();

        HttpContext.Session.SetInt32("clienteId", cliente.Id);
        HttpContext.Session.SetString("clienteNome", cliente.Nome);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string email, string senha)
    {
        var cliente = _db.Clientes.FirstOrDefault(c => c.Email == email && c.Senha == senha);
        if (cliente == null)
        {
            ViewBag.Erro = "Email ou senha incorretos.";
            return View();
        }

        HttpContext.Session.SetInt32("clienteId", cliente.Id);
        HttpContext.Session.SetString("clienteNome", cliente.Nome);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Sair()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult MeusPedidos()
    {
        var id = HttpContext.Session.GetInt32("clienteId");
        if (id == null) return RedirectToAction("Login");

        var pedidos = _db.Pedidos
            .Include(p => p.Itens)
            .ThenInclude(i => i.Produto)
            .Where(p => p.ClienteId == id.Value)
            .ToList();

        return View(pedidos);
    }
}
