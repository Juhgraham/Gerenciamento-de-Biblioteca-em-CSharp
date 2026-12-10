using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Autores;

[Authorize(Roles = Perfis.Bibliotecario)]
public class IndexModel : PageModel
{
    private readonly AutorService _autorService;

    public IndexModel(AutorService autorService)
    {
        _autorService = autorService;
    }

    public List<Autor> Autores { get; set; } = new();

    public async Task OnGetAsync()
    {
        Autores = await _autorService.ListarTodosAsync(incluirLivros: true);
    }
}

