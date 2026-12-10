using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.MeusEmprestimos;

[Authorize(Roles = Perfis.Usuario)]
public class IndexModel : PageModel
{
    private readonly EmprestimoService _emprestimoService;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(
        EmprestimoService emprestimoService,
        UserManager<ApplicationUser> userManager)
    {
        _emprestimoService = emprestimoService;
        _userManager = userManager;
    }

    public List<EmprestimoViewModel> MeusEmprestimos { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrWhiteSpace(userId))
        {
            return RedirectToPage("/Conta/Login");
        }

        MeusEmprestimos = await _emprestimoService.ListarPorUsuarioAsync(userId);
        return Page();
    }
}

