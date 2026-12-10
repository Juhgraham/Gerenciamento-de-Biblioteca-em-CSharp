using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Autores;

[Authorize(Roles = Perfis.Bibliotecario)]
public class EditModel : PageModel
{
    private readonly AutorService _autorService;

    public EditModel(AutorService autorService)
    {
        _autorService = autorService;
    }

    [BindProperty]
    public AutorInputModel AutorInput { get; set; } = new();

    public int AutorId { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var autor = await _autorService.ObterDetalhesAsync(id);
        if (autor is null)
        {
            return NotFound();
        }

        AutorId = autor.AutorId;
        AutorInput = new AutorInputModel
        {
            Nome = autor.Nome,
            Nacionalidade = autor.Nacionalidade
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        AutorId = id;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await _autorService.EditarAsync(id, AutorInput);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            return Page();
        }

        TempData["MensagemSucesso"] = "Autor atualizado com sucesso!";
        return RedirectToPage("./Index");
    }
}

