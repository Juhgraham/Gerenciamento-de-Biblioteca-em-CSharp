using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Usuarios;

[Authorize(Roles = Perfis.Bibliotecario)]
public class IndexModel : PageModel
{
    private readonly UsuarioService _usuarioService;

    public IndexModel(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    public List<UsuarioResumoViewModel> Usuarios { get; set; } = new();

    public async Task OnGetAsync()
    {
        Usuarios = await _usuarioService.ListarTodosAsync();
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

        return RedirectToPage("./Index");
    }
}

