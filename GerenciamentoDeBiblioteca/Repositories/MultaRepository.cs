using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDeBiblioteca.Repositories;

/// <summary>
/// Repositório EF Core para consulta e persistência de multas.
/// </summary>
public class MultaRepository
{
    private readonly ApplicationDbContext _context;

    public MultaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Multa?> ObterPorIdAsync(int id)
    {
        return await _context.Multas
            .Include(m => m.Emprestimo)
                .ThenInclude(e => e!.Livro)
            .Include(m => m.Emprestimo)
                .ThenInclude(e => e!.Usuario)
            .FirstOrDefaultAsync(m => m.MultaId == id);
    }

    public async Task AdicionarAsync(Multa multa)
    {
        await _context.Multas.AddAsync(multa);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }
}

