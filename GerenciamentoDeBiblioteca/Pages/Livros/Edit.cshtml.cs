using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GerenciamentoDeBiblioteca.Pages.Livros;

[Authorize(Roles = Perfis.Bibliotecario)]
public class EditModel : PageModel
{
    private readonly LivroService _livroService;
    private readonly CategoriaService _categoriaService;
    private readonly AutorService _autorService;

    public EditModel(
        LivroService livroService,
        CategoriaService categoriaService,
        AutorService autorService)
    {
        _livroService = livroService;
        _categoriaService = categoriaService;
        _autorService = autorService;
    }

    [BindProperty]
    public LivroInputModel LivroInput { get; set; } = new();

    public int LivroId { get; set; }
    public int EmprestimosAtivos { get; set; }
    public SelectList Categorias { get; set; } = default!;
    public List<Autor> AutoresDisponiveis { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var livro = await _livroService.ObterDetalhesAsync(id);
        if (livro is null)
        {
            return NotFound();
        }

        LivroId = livro.LivroId;
        EmprestimosAtivos = livro.Emprestimos.Count(e => !e.EstaDevolvido);
        LivroInput = new LivroInputModel
        {
            Titulo = livro.Titulo,
            Isbn = livro.Isbn,
            AnoPublicacao = livro.AnoPublicacao,
            CapaUrl = livro.CapaUrl,
            Sinopse = livro.Sinopse,
            QuantidadeTotal = livro.QuantidadeTotal,
            CategoriaId = livro.CategoriaId,
            AutorIds = livro.Autores.Select(a => a.AutorId).ToList()
        };

        await CarregarListasAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        LivroId = id;

        if (!ModelState.IsValid)
        {
            await CarregarDadosAuxiliaresAsync(id);
            return Page();
        }

        var resultado = await _livroService.EditarAsync(id, LivroInput);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            await CarregarDadosAuxiliaresAsync(id);
            return Page();
        }

        TempData["MensagemSucesso"] = "Livro atualizado com sucesso!";
        return RedirectToPage("./Details", new { id });
    }

    private async Task CarregarDadosAuxiliaresAsync(int id)
    {
        var livro = await _livroService.ObterDetalhesAsync(id);
        EmprestimosAtivos = livro?.Emprestimos.Count(e => !e.EstaDevolvido) ?? 0;
        await CarregarListasAsync();
    }

    private async Task CarregarListasAsync()
    {
        var categorias = await _categoriaService.ListarTodasAsync();
        Categorias = new SelectList(
            categorias,
            nameof(Categoria.CategoriaId),
            nameof(Categoria.Nome),
            LivroInput.CategoriaId);

        AutoresDisponiveis = await _autorService.ListarTodosAsync();
    }
}

