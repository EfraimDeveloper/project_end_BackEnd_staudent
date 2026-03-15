using Microsoft.EntityFrameworkCore;
using AlunosApi.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
namespace AlunosApi.Context
{
    public class AppDbContext:IdentityDbContext<IdentityUser>
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
        
        }

        public virtual DbSet<Aluno> Alunos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Aluno>().HasData(
                new Aluno
                {
                    Id = 1,
                    Nome = "Efraim Luis Marcelino",
                    Email = "Efraim@alicesoft.pt",
                    Idade = 24
                },
                new Aluno
                {
                    Id = 2,
                    Nome = "Alice mundele",
                    Email = "Alice@gmail.com",
                    Idade = 60
                }

                );
        }



    }
}
