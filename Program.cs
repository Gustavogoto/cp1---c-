using RM550241_Checkpoint.Data;
using RM550241_Checkpoint.Models;
using Microsoft.EntityFrameworkCore;

Console.WriteLine("Iniciando a aplicação...");

try
{
    using (var context = new RM550241_Context())
    {
        Console.WriteLine("Criando ou garantindo que o banco de dados existe...");
        context.Database.EnsureCreated();

        Console.WriteLine("Adicionando um novo Fornecedor...");
        var fornecedor = new RM550241_Fornecedor
        {
            nrCEP = "01000-000",
            dsEndereco = "Rua da Paz, 123",
            Estado = "SP",
            Cidade = "São Paulo"
        };
        context.Fornecedores.Add(fornecedor);
        context.SaveChanges();
        Console.WriteLine($"Fornecedor com endereço '{fornecedor.dsEndereco}' adicionado com sucesso!");

        Console.WriteLine("Adicionando um novo Produto...");
        var produto = new RM550241_Produto
        {
            Nome = "Xbox Series X",
            Preco = 4500.00m,
            Estoque = 150,
            Fornecedor = fornecedor
        };
        context.Produtos.Add(produto);
        context.SaveChanges();
        Console.WriteLine($"Produto '{produto.Nome}' adicionado com sucesso!");

        Console.WriteLine("Buscando todos os produtos...");
        var todosOsProdutos = context.Produtos.Include(p => p.Fornecedor).ToList();
        foreach (var p in todosOsProdutos)
        {
            Console.WriteLine($"\n--- Produto: {p.Nome} ---");
            Console.WriteLine($"Preço: R${p.Preco}");
            Console.WriteLine($"Estoque: {p.Estoque}");
            Console.WriteLine($"Fornecedor: {p.Fornecedor.dsEndereco}");
        }

        Console.WriteLine("\nOperação concluída.");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Ocorreu um erro: {ex.Message}");
    Console.WriteLine($"Detalhes: {ex.InnerException?.Message}");
}