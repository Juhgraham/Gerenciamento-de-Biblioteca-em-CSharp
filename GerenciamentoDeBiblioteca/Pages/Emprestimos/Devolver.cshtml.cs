using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Emprestimos;

[Authorize(Roles = Perfis.Bibliotecario)]
public class DevolverModel : PageModel
{
    private readonly EmprestimoService _emprestimoService;

    public DevolverModel(EmprestimoService emprestimoService)
    {
        _emprestimoService = emprestimoService;
    }

    [BindProperty]
    public DevolucaoInputModel DevolucaoInput { get; set; } = new();

    public EmprestimoViewModel Emprestimo { get; set; } = default!;
    public decimal ValorMultaDiaria { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var emprestimo = await _emprestimoService.ObterPorIdAsync(id);
        if (emprestimo is null)
        {
            return NotFound();
        }

        if (emprestimo.DataDevolucao.HasValue)
        {
            TempData["MensagemErro"] = "Este empréstimo já foi devolvido.";
            return RedirectToPage("./Details", new { id });
        }

        Emprestimo = emprestimo;
        ValorMultaDiaria = _emprestimoService.ObterValorMultaDiaria();
        DevolucaoInput = new DevolucaoInputModel
        {
            EmprestimoId = id,
            DataDevolucao = DateOnly.FromDateTime(DateTime.Today)
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        DevolucaoInput.EmprestimoId = id;
        ValorMultaDiaria = _emprestimoService.ObterValorMultaDiaria();

        if (!ModelState.IsValid)
        {
            return await RecarregarPaginaComErroAsync(id);
        }

        var resultado = await _emprestimoService.RegistrarDevolucaoAsync(DevolucaoInput);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            return await RecarregarPaginaComErroAsync(id);
        }

        var devolvido = resultado.Dados!;
        TempData["MensagemSucesso"] = devolvido.DiasAtraso > 0
            ? $"Devolução registrada com {devolvido.DiasAtraso} dia(s) de atraso. Multa gerada: {devolvido.ValorMulta:C}."
            : "Devolução registrada dentro do prazo sem multa!";

        return RedirectToPage("./Details", new { id });
    }

    private async Task<IActionResult> RecarregarPaginaComErroAsync(int id)
    {
        var emprestimo = await _emprestimoService.ObterPorIdAsync(id);
        if (emprestimo is null)
        {
            return NotFound();
        }

        Emprestimo = emprestimo;
        return Page();
    }
}

