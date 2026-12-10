using GerenciamentoDeBiblioteca.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDeBiblioteca.Data;

/// <summary>
/// Contexto principal da aplicação integrando ASP.NET Core Identity e entidades da biblioteca.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Livro> Livros { get; set; } = default!;
    public DbSet<Autor> Autores { get; set; } = default!;
    public DbSet<Categoria> Categorias { get; set; } = default!;
    public DbSet<Emprestimo> Emprestimos { get; set; } = default!;
    public DbSet<Multa> Multas { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
