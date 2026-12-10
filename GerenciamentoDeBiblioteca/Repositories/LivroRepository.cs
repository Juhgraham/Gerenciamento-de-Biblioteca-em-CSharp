using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDeBiblioteca.Repositories;

/// <summary>
/// Repositório EF Core para consulta e persistência de livros do acervo.
/// </summary>
public class LivroRepository
{
    private readonly ApplicationDbContext _context;

    public LivroRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Livro>> ListarAsync(
        string? termoTitulo = null,
        string? termoAutor = null,
        int? categoriaId = null,
        bool apenasDisponiveis = false,
        bool incluirInativos = false)
    {
        IQueryable<Livro> query = _context.Livros
            .Include(l => l.Categoria)
            .Include(l => l.Autores);

        if (!incluirInativos)
        {
            query = query.Where(l => l.Ativo);
        }

        if (!string.IsNullOrWhiteSpace(termoTitulo))
        {
            var termo = termoTitulo.Trim();
            query = query.Where(l => l.Titulo.Contains(termo));
        }

        if (!string.IsNullOrWhiteSpace(termoAutor))
        {
            var autor = termoAutor.Trim();
            query = query.Where(l => l.Autores.Any(a => a.Nome.Contains(autor)));
        }

        if (categoriaId.HasValue && categoriaId.Value > 0)
        {
            query = query.Where(l => l.CategoriaId == categoriaId.Value);
        }

        if (apenasDisponiveis)
        {
            query = query.Where(l => l.QuantidadeDisponivel > 0);
        }

        return await query
            .OrderBy(l => l.Titulo)
            .ToListAsync();
    }

    public async Task<Livro?> ObterPorIdAsync(int id, bool incluirRelacionamentos = true)
    {
        IQueryable<Livro> query = _context.Livros;

        if (incluirRelacionamentos)
        {
            query = query
                .Include(l => l.Categoria)
                .Include(l => l.Autores)
                .Include(l => l.Emprestimos);
        }

        return await query.FirstOrDefaultAsync(l => l.LivroId == id);
    }

    public async Task<bool> ExisteIsbnAsync(string isbn, int? ignorarLivroId = null)
    {
        return await _context.Livros.AnyAsync(l =>
            l.Isbn == isbn &&
            (!ignorarLivroId.HasValue || l.LivroId != ignorarLivroId.Value));
    }

    public async Task<bool> PossuiEmprestimoAtivoAsync(int livroId)
    {
        return await _context.Emprestimos.AnyAsync(e =>
            e.LivroId == livroId && e.DataDevolucao == null);
    }

    public async Task<bool> PossuiQualquerEmprestimoAsync(int livroId)
    {
        return await _context.Emprestimos.AnyAsync(e => e.LivroId == livroId);
    }

    public async Task<int> ContarEmprestimosAtivosAsync(int livroId)
    {
        return await _context.Emprestimos.CountAsync(e =>
            e.LivroId == livroId && e.DataDevolucao == null);
    }

    public async Task AdicionarAsync(Livro livro)
    {
        await _context.Livros.AddAsync(livro);
    }

    public void Remover(Livro livro)
    {
        _context.Livros.Remove(livro);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }
}

