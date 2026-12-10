using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages;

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

    public DashboardViewModel Dashboard { get; set; } = new();
    public string NomeUsuario { get; set; } = string.Empty;
    public bool EhBibliotecario { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var usuario = await _userManager.GetUserAsync(User);
        if (usuario is null)
        {
            return RedirectToPage("/Conta/Login");
        }

        NomeUsuario = usuario.NomeCompleto;
        EhBibliotecario = User.IsInRole(Perfis.Bibliotecario);

        Dashboard = EhBibliotecario
            ? await _emprestimoService.ObterDashboardBibliotecarioAsync()
            : await _emprestimoService.ObterDashboardUsuarioAsync(usuario.Id);

        return Page();
    }
}
