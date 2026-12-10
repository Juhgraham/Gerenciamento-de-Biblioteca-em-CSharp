using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Categorias;

[Authorize(Roles = Perfis.Bibliotecario)]
public class DetailsModel : PageModel
{
    private readonly CategoriaService _categoriaService;

    public DetailsModel(CategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    public Categoria Categoria { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var categoria = await _categoriaService.ObterDetalhesAsync(id);
        if (categoria is null)
        {
            return NotFound();
        }

        Categoria = categoria;
        return Page();
    }
}

