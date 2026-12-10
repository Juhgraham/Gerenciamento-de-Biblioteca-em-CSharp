using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Autores;

[Authorize(Roles = Perfis.Bibliotecario)]
public class CreateModel : PageModel
{
    private readonly AutorService _autorService;

    public CreateModel(AutorService autorService)
    {
        _autorService = autorService;
    }

    [BindProperty]
    public AutorInputModel AutorInput { get; set; } = new();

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

        var resultado = await _autorService.CadastrarAsync(AutorInput);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            return Page();
        }

        TempData["MensagemSucesso"] = $"Autor '{resultado.Dados!.Nome}' cadastrado com sucesso!";
        return RedirectToPage("./Index");
    }
}

