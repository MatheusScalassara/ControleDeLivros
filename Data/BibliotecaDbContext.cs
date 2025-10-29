using Microsoft.EntityFrameworkCore;
using ControleDeLivros.Models;

namespace ControleDeLivros.Data;

public class BibliotecaDbContext : DbContext
{
    public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : base(options)
    {
    }
    public DbSet<Livros> Livros { get; set; }

    public DbSet<Categoria> Categorias { get; set; }
}
