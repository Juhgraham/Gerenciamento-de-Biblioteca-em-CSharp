using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Livros;

[Authorize(Roles = Perfis.Bibliotecario)]
public class DeleteModel : PageModel
{
    private readonly LivroService _livroService;

    public DeleteModel(LivroService livroService)
    {
        _livroService = livroService;
    }

    public Livro Livro { get; set; } = default!;
    public int EmprestimosAtivos { get; set; }
    public int TotalEmprestimos { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var livro = await _livroService.ObterDetalhesAsync(id);
        if (livro is null)
        {
            return NotFound();
        }

        CarregarResumo(livro);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var resultado = await _livroService.ExcluirOuDesativarAsync(id);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            var livro = await _livroService.ObterDetalhesAsync(id);
            if (livro is null)
            {
                return NotFound();
            }

            CarregarResumo(livro);
            return Page();
        }

        TempData["MensagemSucesso"] = resultado.Dados;
        return RedirectToPage("./Index");
    }

    private void CarregarResumo(Livro livro)
    {
        Livro = livro;
        EmprestimosAtivos = livro.Emprestimos.Count(e => !e.EstaDevolvido);
        TotalEmprestimos = livro.Emprestimos.Count;
    }
}

