using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Usuarios;

[Authorize(Roles = Perfis.Bibliotecario)]
public class DetailsModel : PageModel
{
    private readonly UsuarioService _usuarioService;
    private readonly EmprestimoService _emprestimoService;

    public DetailsModel(
        UsuarioService usuarioService,
        EmprestimoService emprestimoService)
    {
        _usuarioService = usuarioService;
        _emprestimoService = emprestimoService;
    }

    public ApplicationUser Usuario { get; set; } = default!;
    public List<EmprestimoViewModel> HistoricoEmprestimos { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(string id)
    {
        var usuario = await _usuarioService.ObterPorIdAsync(id);
        if (usuario is null)
        {
            return NotFound();
        }

        Usuario = usuario;
        HistoricoEmprestimos = await _emprestimoService.ListarPorUsuarioAsync(id);
        return Page();
    }

    public async Task<IActionResult> OnPostReativarAsync(string id)
    {
        var resultado = await _usuarioService.ReativarAsync(id);
        if (resultado.Sucesso)
        {
            TempData["MensagemSucesso"] = "Usuário reativado com sucesso!";
        }
        else
        {
            TempData["MensagemErro"] = resultado.MensagemErro;
        }

        return RedirectToPage("./Details", new { id });
    }
}

