using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Usuarios;

[Authorize(Roles = Perfis.Bibliotecario)]
public class CreateModel : PageModel
{
    private readonly UsuarioService _usuarioService;

    public CreateModel(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [BindProperty]
    public UsuarioInputModel UsuarioInput { get; set; } = new();

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await _usuarioService.CadastrarAsync(UsuarioInput);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            return Page();
        }

        TempData["MensagemSucesso"] = $"Usuário '{resultado.Dados!.NomeCompleto}' cadastrado com sucesso!";
        return RedirectToPage("./Index");
    }
}

