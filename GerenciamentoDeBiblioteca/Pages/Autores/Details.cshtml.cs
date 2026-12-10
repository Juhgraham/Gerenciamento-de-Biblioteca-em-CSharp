using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Autores;

[Authorize(Roles = Perfis.Bibliotecario)]
public class DetailsModel : PageModel
{
    private readonly AutorService _autorService;

    public DetailsModel(AutorService autorService)
    {
        _autorService = autorService;
    }

    public Autor Autor { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var autor = await _autorService.ObterDetalhesAsync(id);
        if (autor is null)
        {
            return NotFound();
        }

        Autor = autor;
        return Page();
    }
}

