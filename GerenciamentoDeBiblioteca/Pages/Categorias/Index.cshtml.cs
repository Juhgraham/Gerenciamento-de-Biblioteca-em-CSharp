using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Categorias;

[Authorize(Roles = Perfis.Bibliotecario)]
public class IndexModel : PageModel
{
    private readonly CategoriaService _categoriaService;

    public IndexModel(CategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    public List<Categoria> Categorias { get; set; } = new();

    public async Task OnGetAsync()
    {
        Categorias = await _categoriaService.ListarTodasAsync(incluirLivros: true);
    }
}

