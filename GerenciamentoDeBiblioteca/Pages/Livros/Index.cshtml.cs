using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GerenciamentoDeBiblioteca.Pages.Livros;

public class IndexModel : PageModel
{
    private readonly LivroService _livroService;
    private readonly CategoriaService _categoriaService;

    public IndexModel(
        LivroService livroService,
        CategoriaService categoriaService)
    {
        _livroService = livroService;
        _categoriaService = categoriaService;
    }

    [BindProperty(SupportsGet = true)]
    public string? Titulo { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Autor { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? CategoriaId { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool ApenasDisponiveis { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool IncluirInativos { get; set; }

    public SelectList Categorias { get; set; } = default!;
    public List<Livro> Livros { get; set; } = new();

    public async Task OnGetAsync()
    {
        var ehBibliotecario = User.IsInRole(Perfis.Bibliotecario);
        var mostrarInativos = ehBibliotecario && IncluirInativos;

        var categorias = await _categoriaService.ListarTodasAsync();
        Categorias = new SelectList(categorias, nameof(Categoria.CategoriaId), nameof(Categoria.Nome), CategoriaId);

        Livros = await _livroService.PesquisarAsync(
            Titulo,
            Autor,
            CategoriaId,
            ApenasDisponiveis,
            mostrarInativos);
    }

    public async Task<IActionResult> OnPostReativarAsync(int id)
    {
        if (!User.IsInRole(Perfis.Bibliotecario))
        {
            return Forbid();
        }

        var resultado = await _livroService.ReativarAsync(id);
        if (resultado.Sucesso)
        {
            TempData["MensagemSucesso"] = "Livro reativado com sucesso!";
        }
        else
        {
            TempData["MensagemErro"] = resultado.MensagemErro;
        }

        return RedirectToPage("./Index", new
        {
            Titulo,
            Autor,
            CategoriaId,
            ApenasDisponiveis,
            IncluirInativos
        });
    }
}

