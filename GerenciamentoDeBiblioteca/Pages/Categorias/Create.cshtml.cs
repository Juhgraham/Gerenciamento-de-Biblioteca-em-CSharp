using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Categorias;

[Authorize(Roles = Perfis.Bibliotecario)]
public class CreateModel : PageModel
{
    private readonly CategoriaService _categoriaService;

    public CreateModel(CategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [BindProperty]
    public CategoriaInputModel CategoriaInput { get; set; } = new();

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await _categoriaService.CadastrarAsync(CategoriaInput);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            return Page();
        }

        TempData["MensagemSucesso"] = $"Categoria '{resultado.Dados!.Nome}' cadastrada com sucesso!";
        return RedirectToPage("./Index");
    }
}

