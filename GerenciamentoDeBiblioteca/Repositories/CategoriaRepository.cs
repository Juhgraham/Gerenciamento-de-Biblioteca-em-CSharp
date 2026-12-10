using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDeBiblioteca.Repositories;

/// <summary>
/// Repositório EF Core para consulta e persistência de categorias.
/// </summary>
public class CategoriaRepository
{
    private readonly ApplicationDbContext _context;

    public CategoriaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Categoria>> ListarTodasAsync(bool incluirLivros = false)
    {
        IQueryable<Categoria> query = _context.Categorias;

        if (incluirLivros)
        {
            query = query.Include(c => c.Livros);
        }

        return await query
            .OrderBy(c => c.Nome)
            .ToListAsync();
    }

    public async Task<Categoria?> ObterPorIdAsync(int id, bool incluirLivros = false)
    {
        IQueryable<Categoria> query = _context.Categorias;

        if (incluirLivros)
        {
            query = query
                .Include(c => c.Livros)
                .ThenInclude(l => l.Autores);
        }

        return await query.FirstOrDefaultAsync(c => c.CategoriaId == id);
    }

    public async Task<bool> ExisteNomeAsync(string nome, int? ignorarCategoriaId = null)
    {
        var nomeNormalizado = nome.Trim().ToLower();
        return await _context.Categorias.AnyAsync(c =>
            c.Nome.ToLower() == nomeNormalizado &&
            (!ignorarCategoriaId.HasValue || c.CategoriaId != ignorarCategoriaId.Value));
    }

    public async Task<bool> PossuiLivrosAsync(int categoriaId)
    {
        return await _context.Livros.AnyAsync(l => l.CategoriaId == categoriaId);
    }

    public async Task AdicionarAsync(Categoria categoria)
    {
        await _context.Categorias.AddAsync(categoria);
    }

    public void Remover(Categoria categoria)
    {
        _context.Categorias.Remove(categoria);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }
}

