using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.MeusEmprestimos;

[Authorize(Roles = Perfis.Usuario)]
public class AtrasosModel : PageModel
{
    private readonly EmprestimoService _emprestimoService;
    private readonly UserManager<ApplicationUser> _userManager;

    public AtrasosModel(
        EmprestimoService emprestimoService,
        UserManager<ApplicationUser> userManager)
    {
        _emprestimoService = emprestimoService;
        _userManager = userManager;
    }

    public List<EmprestimoViewModel> MeusAtrasos { get; set; } = new();
    public decimal ValorMultaDiaria { get; set; }
    public decimal TotalPendente { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return RedirectToPage("/Conta/Login");
        }

        ValorMultaDiaria = _emprestimoService.ObterValorMultaDiaria();
        MeusAtrasos = await _emprestimoService.ListarAtrasosEMultasAsync(userId);
        TotalPendente = MeusAtrasos
            .Where(e => e.PossuiMultaPendente)
            .Sum(e => e.ValorMulta);

        return Page();
    }
}

