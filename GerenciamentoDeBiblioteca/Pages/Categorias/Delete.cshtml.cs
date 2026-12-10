using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Categorias;

[Authorize(Roles = Perfis.Bibliotecario)]
public class DeleteModel : PageModel
{
    private readonly CategoriaService _categoriaService;

    public DeleteModel(CategoriaService categoriaService)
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

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var resultado = await _categoriaService.ExcluirAsync(id);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            var categoria = await _categoriaService.ObterDetalhesAsync(id);
            if (categoria is null)
            {
                return NotFound();
            }

            Categoria = categoria;
            return Page();
        }

        TempData["MensagemSucesso"] = "Categoria excluída com sucesso!";
        return RedirectToPage("./Index");
    }
}

