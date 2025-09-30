using Microsoft.EntityFrameworkCore;

namespace TodoList.Models
{
    public class TodoContext : DbContext
    {
        public TodoContext(DbContextOptions<TodoContext> options) : base(options) { }

        public DbSet<Todo> Todos => Set<Todo>();
        public DbSet<Category> Categories => Set<Category>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuração Category
            modelBuilder.Entity<Category>()
                .Property(e => e.Description)
                .IsRequired();

            // Configuração Todo
            modelBuilder.Entity<Todo>()
                .Property(e => e.Title)
                .IsRequired();

            modelBuilder.Entity<Todo>()
                .Property(e => e.Description)
                .IsRequired();

            // Seed inicial
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Description = "Trabalho" },
                new Category { Id = 2, Description = "Pessoal" },
                new Category { Id = 3, Description = "Outros" }
            );
        }
    }
}
