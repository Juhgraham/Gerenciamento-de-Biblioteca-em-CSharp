using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Emprestimos;

[Authorize(Roles = Perfis.Bibliotecario)]
public class AtrasadosModel : PageModel
{
    private readonly EmprestimoService _emprestimoService;

    public AtrasadosModel(EmprestimoService emprestimoService)
    {
        _emprestimoService = emprestimoService;
    }

    public List<EmprestimoViewModel> Emprestimos { get; set; } = new();
    public decimal ValorMultaDiaria { get; set; }
    public decimal TotalMultasPendentes { get; set; }

    public async Task OnGetAsync()
    {
        ValorMultaDiaria = _emprestimoService.ObterValorMultaDiaria();
        Emprestimos = await _emprestimoService.ListarAtrasosEMultasAsync();
        TotalMultasPendentes = Emprestimos
            .Where(e => e.PossuiMultaPendente)
            .Sum(e => e.ValorMulta);
    }

    public async Task<IActionResult> OnPostPagarMultaAsync(int multaId)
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

        return RedirectToPage("./Atrasados");
    }
}

