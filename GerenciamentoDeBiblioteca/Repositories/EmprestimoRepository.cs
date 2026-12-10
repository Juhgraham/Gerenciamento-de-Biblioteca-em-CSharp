using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDeBiblioteca.Repositories;

/// <summary>
/// Repositório EF Core para consulta e persistência de empréstimos.
/// </summary>
public class EmprestimoRepository
{
    private readonly ApplicationDbContext _context;

    public EmprestimoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Emprestimo>> ListarTodosAsync()
    {
        return await _context.Emprestimos
            .Include(e => e.Livro)
            .Include(e => e.Usuario)
            .Include(e => e.Multa)
            .OrderByDescending(e => e.DataDevolucao == null)
            .ThenBy(e => e.DataPrevistaDevolucao)
            .ToListAsync();
    }

    public async Task<List<Emprestimo>> ListarPorUsuarioAsync(string usuarioId)
    {
        return await _context.Emprestimos
            .Include(e => e.Livro)
            .Include(e => e.Usuario)
            .Include(e => e.Multa)
            .Where(e => e.UsuarioId == usuarioId)
            .OrderByDescending(e => e.DataDevolucao == null)
            .ThenBy(e => e.DataPrevistaDevolucao)
            .ToListAsync();
    }

    public async Task<Emprestimo?> ObterPorIdAsync(int id)
    {
        return await _context.Emprestimos
            .Include(e => e.Livro)
            .Include(e => e.Usuario)
            .Include(e => e.Multa)
            .FirstOrDefaultAsync(e => e.EmprestimoId == id);
    }

    public async Task<bool> UsuarioPossuiEmprestimoAtivoAsync(string usuarioId)
    {
        return await _context.Emprestimos.AnyAsync(e =>
            e.UsuarioId == usuarioId && e.DataDevolucao == null);
    }

    public async Task<int> ContarAtivosPorUsuarioAsync(string usuarioId)
    {
        return await _context.Emprestimos.CountAsync(e =>
            e.UsuarioId == usuarioId && e.DataDevolucao == null);
    }

    public async Task<int> ContarTotalPorUsuarioAsync(string usuarioId)
    {
        return await _context.Emprestimos.CountAsync(e => e.UsuarioId == usuarioId);
    }

    public async Task AdicionarAsync(Emprestimo emprestimo)
    {
        await _context.Emprestimos.AddAsync(emprestimo);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }
}

