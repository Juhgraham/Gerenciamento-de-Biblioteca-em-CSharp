using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDeBiblioteca.Repositories;

/// <summary>
/// Repositório EF Core para consulta e persistência de autores.
/// </summary>
public class AutorRepository
{
    private readonly ApplicationDbContext _context;

    public AutorRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Autor>> ListarTodosAsync(bool incluirLivros = false)
    {
        IQueryable<Autor> query = _context.Autores;

        if (incluirLivros)
        {
            query = query.Include(a => a.Livros);
        }

        return await query
            .OrderBy(a => a.Nome)
            .ToListAsync();
    }

    public async Task<Autor?> ObterPorIdAsync(int id, bool incluirLivros = false)
    {
        IQueryable<Autor> query = _context.Autores;

        if (incluirLivros)
        {
            query = query
                .Include(a => a.Livros)
                .ThenInclude(l => l.Categoria);
        }

        return await query.FirstOrDefaultAsync(a => a.AutorId == id);
    }

    public async Task<List<Autor>> ObterPorIdsAsync(IEnumerable<int> ids)
    {
        var listaIds = ids.Distinct().ToList();
        if (listaIds.Count == 0)
        {
            return new List<Autor>();
        }

        return await _context.Autores
            .Where(a => listaIds.Contains(a.AutorId))
            .ToListAsync();
    }

    public async Task<Autor?> ObterPorNomeAsync(string nome)
    {
        var nomeNormalizado = nome.Trim().ToLower();
        return await _context.Autores
            .FirstOrDefaultAsync(a => a.Nome.ToLower() == nomeNormalizado);
    }

    public async Task AdicionarAsync(Autor autor)
    {
        await _context.Autores.AddAsync(autor);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }
}

