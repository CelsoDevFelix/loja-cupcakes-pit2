CREATE TABLE Categorias (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome TEXT NOT NULL
);

CREATE TABLE Produtos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome TEXT NOT NULL,
    Sabor TEXT NOT NULL,
    Tamanho TEXT NOT NULL,
    Ocasiao TEXT NOT NULL,
    Destaque INTEGER NOT NULL,
    Preco REAL NOT NULL,
    Estoque INTEGER NOT NULL,
    Ativo INTEGER NOT NULL,
    Descricao TEXT,
    CategoriaId INTEGER NOT NULL
);

CREATE TABLE Clientes (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nome TEXT NOT NULL,
    Email TEXT NOT NULL UNIQUE,
    Telefone TEXT NOT NULL,
    Senha TEXT NOT NULL,
    Rua TEXT NOT NULL,
    Numero TEXT NOT NULL,
    Complemento TEXT,
    Referencia TEXT,
    Cidade TEXT NOT NULL,
    Cep TEXT NOT NULL
);

CREATE TABLE Pedidos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    DataPedido TEXT NOT NULL,
    Status TEXT NOT NULL,
    ValorTotal REAL NOT NULL,
    FormaPagamento TEXT NOT NULL,
    EnderecoEntrega TEXT NOT NULL,
    ClienteId INTEGER NOT NULL
);

CREATE TABLE ItensPedido (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Quantidade INTEGER NOT NULL,
    PrecoUnitario REAL NOT NULL,
    Subtotal REAL NOT NULL,
    PedidoId INTEGER NOT NULL,
    ProdutoId INTEGER NOT NULL
);
