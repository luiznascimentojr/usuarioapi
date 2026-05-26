
using FilmesApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmesApi.Data;


public class FilmeContext : DbContext
{
    public FilmeContext(DbContextOptions<FilmeContext> opts) : base(opts) // passa as opcoes para odbcontext
    {
    
    }

    public DbSet<Filme> Filme { get; set; } // Conjunto de dados do tipo filme, onde o nome da tabela é filme

}
