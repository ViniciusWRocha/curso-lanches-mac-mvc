// Importa o namespace onde estão definidos os modelos (classes) do domínio, como Categoria e Lanche.
using LanchesMac.Models;

// Importa o namespace do Entity Framework Core, que é o ORM (Object-Relational Mapper) utilizado.
using Microsoft.EntityFrameworkCore;

namespace LanchesMac.Context // Define o namespace do projeto onde essa classe está localizada.
{
    // A classe AppDbContext herda de DbContext, a classe base do Entity Framework Core
    // que gerencia a conexão com o banco de dados e o mapeamento dos modelos.
    public class AppDbContext : DbContext
    {
        // Construtor da classe AppDbContext.
        // Recebe uma instância de DbContextOptions com a configuração da conexão (string de conexão, provedor, etc.)
        // e passa essa instância para a classe base (DbContext).
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Define uma propriedade DbSet para a entidade Categoria.
        // Essa propriedade representa a tabela "Categorias" no banco de dados.
        // Permite consultar, adicionar, remover e atualizar objetos do tipo Categoria.
        public DbSet<Categoria> Categorias { get; set; }

        // Define uma propriedade DbSet para a entidade Lanche.
        // Essa propriedade representa a tabela "Lanches" no banco de dados.
        // Funciona como uma coleção de dados da entidade Lanche que será gerenciada pelo EF Core.
        public DbSet<Lanche> Lanches { get; set; }
    }
}
