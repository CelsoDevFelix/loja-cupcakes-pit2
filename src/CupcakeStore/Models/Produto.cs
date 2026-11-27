namespace CupcakeStore.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; }
}

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Sabor { get; set; }
    public string Tamanho { get; set; }
    public string Ocasiao { get; set; }
    public bool Destaque { get; set; }
    public decimal Preco { get; set; }
    public int Estoque { get; set; }
    public bool Ativo { get; set; }
    public string Descricao { get; set; }
    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; }
}
