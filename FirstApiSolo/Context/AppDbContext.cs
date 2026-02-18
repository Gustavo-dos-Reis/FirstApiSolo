using FirstApiSolo.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstApiSolo.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Funcionario>().HasData(
                 new Funcionario
                 {
                     Id = 1,
                     Nome = "Maria da Penha",
                     Cargo = "Analista de Sistemas",
                     Email = "mariapenha@yahoo.conm",
                     Idade = 23
                 },
                new Funcionario
                {
                    Id = 2,
                    Nome = "Manuel Bueno",
                    Cargo = "Desenvolvedor",
                    Email = "manuelbueno@yahoo.com",
                    Idade = 22

                }
                );
        }

        public DbSet<Funcionario> Funcionarios { get; set; }
    }
}
