using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Categorias;

[Authorize(Roles = Perfis.Bibliotecario)]
public class EditModel : PageModel
{
    private readonly CategoriaService _categoriaService;

    public EditModel(CategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [BindProperty]
    public CategoriaInputModel CategoriaInput { get; set; } = new();

    public int CategoriaId { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var categoria = await _categoriaService.ObterDetalhesAsync(id);
        if (categoria is null)
        {
            return NotFound();
        }

        CategoriaId = categoria.CategoriaId;
        CategoriaInput = new CategoriaInputModel
        {
            Nome = categoria.Nome,
            Descricao = categoria.Descricao
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        CategoriaId = id;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await _categoriaService.EditarAsync(id, CategoriaInput);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            return Page();
        }

        TempData["MensagemSucesso"] = "Categoria atualizada com sucesso!";
        return RedirectToPage("./Index");
    }
}

