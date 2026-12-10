using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Livros;

public class DetailsModel : PageModel
{
    private readonly LivroService _livroService;

    public DetailsModel(LivroService livroService)
    {
        _livroService = livroService;
    }

    public Livro Livro { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var livro = await _livroService.ObterDetalhesAsync(id);
        if (livro is null)
        {
            return NotFound();
        }

        if (!livro.Ativo && !User.IsInRole(Perfis.Bibliotecario))
        {
            return NotFound();
        }

        Livro = livro;
        return Page();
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

        return RedirectToPage("./Details", new { id });
    }
}

