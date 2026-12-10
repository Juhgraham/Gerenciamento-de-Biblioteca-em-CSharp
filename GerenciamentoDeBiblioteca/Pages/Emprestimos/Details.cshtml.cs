using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Emprestimos;

[Authorize(Roles = Perfis.Bibliotecario)]
public class DetailsModel : PageModel
{
    private readonly EmprestimoService _emprestimoService;

    public DetailsModel(EmprestimoService emprestimoService)
    {
        _emprestimoService = emprestimoService;
    }

    public EmprestimoViewModel Emprestimo { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var emprestimo = await _emprestimoService.ObterPorIdAsync(id);
        if (emprestimo is null)
        {
            return NotFound();
        }

        Emprestimo = emprestimo;
        return Page();
    }

    public async Task<IActionResult> OnPostPagarMultaAsync(int id, int multaId)
    {
        var resultado = await _emprestimoService.MarcarMultaComoPagaAsync(multaId);
        if (resultado.Sucesso)
        {
            TempData["MensagemSucesso"] = "Multa marcada como paga!";
        }
        else
        {
            TempData["MensagemErro"] = resultado.MensagemErro;
        }

        return RedirectToPage("./Details", new { id });
    }
}

