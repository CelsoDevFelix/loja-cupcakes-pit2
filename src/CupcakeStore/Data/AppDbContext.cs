using CupcakeStore.Models;
using Microsoft.EntityFrameworkCore;

namespace CupcakeStore.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Produto> Produtos { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<ItemPedido> ItensPedido { get; set; }
}

public static class BancoInicial
{
    public static void Popular(AppDbContext db)
    {
        if (db.Categorias.Any()) return;

        var c1 = new Categoria { Nome = "Classicos" };
        var c2 = new Categoria { Nome = "Gourmet" };
        var c3 = new Categoria { Nome = "Festas" };
        db.Categorias.AddRange(c1, c2, c3);
        db.SaveChanges();

        db.Produtos.AddRange(
            new Produto { Nome = "Cupcake de Brigadeiro", Sabor = "Chocolate", Tamanho = "Tradicional", Ocasiao = "Dia a Dia", Destaque = true, Preco = 12.00m, Estoque = 15, Ativo = true, CategoriaId = c1.Id, Descricao = "Massa de chocolate com cobertura de brigadeiro." },
            new Produto { Nome = "Cupcake Red Velvet", Sabor = "Red Velvet", Tamanho = "Tradicional", Ocasiao = "Aniversario", Destaque = true, Preco = 14.00m, Estoque = 10, Ativo = true, CategoriaId = c2.Id, Descricao = "Massa vermelha com creme de cream cheese." },
            new Produto { Nome = "Cupcake de Morango", Sabor = "Morango", Tamanho = "Mini", Ocasiao = "Infantil", Destaque = false, Preco = 9.50m, Estoque = 20, Ativo = true, CategoriaId = c1.Id, Descricao = "Massa de baunilha com recheio de morango." },
            new Produto { Nome = "Cupcake de Limao", Sabor = "Limao", Tamanho = "Tradicional", Ocasiao = "Dia a Dia", Destaque = false, Preco = 11.00m, Estoque = 12, Ativo = true, CategoriaId = c2.Id, Descricao = "Cobertura de mousse de limao." },
            new Produto { Nome = "Cupcake de Pistache", Sabor = "Pistache", Tamanho = "Festa", Ocasiao = "Casamento", Destaque = true, Preco = 16.00m, Estoque = 8, Ativo = true, CategoriaId = c3.Id, Descricao = "Creme de pistache para eventos." },
            new Produto { Nome = "Cupcake Doce de Leite", Sabor = "Doce de Leite", Tamanho = "Tradicional", Ocasiao = "Aniversario", Destaque = false, Preco = 12.50m, Estoque = 10, Ativo = true, CategoriaId = c1.Id, Descricao = "Recheio de doce de leite cremoso." }
        );
        db.SaveChanges();
    }
}
