using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Usuarios;

[Authorize(Roles = Perfis.Bibliotecario)]
public class EditModel : PageModel
{
    private readonly UsuarioService _usuarioService;

    public EditModel(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [BindProperty]
    public UsuarioInputModel UsuarioInput { get; set; } = new();

    public string UsuarioId { get; set; } = string.Empty;

    public async Task<IActionResult> OnGetAsync(string id)
    {
        var usuario = await _usuarioService.ObterPorIdAsync(id);
        if (usuario is null)
        {
            return NotFound();
        }

        UsuarioId = usuario.Id;
        UsuarioInput = new UsuarioInputModel
        {
            NomeCompleto = usuario.NomeCompleto,
            Cpf = usuario.Cpf ?? usuario.UserName ?? string.Empty,
            Email = usuario.Email,
            Telefone = usuario.PhoneNumber
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string id)
    {
        UsuarioId = id;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var resultado = await _usuarioService.EditarAsync(id, UsuarioInput);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            return Page();
        }

        TempData["MensagemSucesso"] = "Usuário atualizado com sucesso!";
        return RedirectToPage("./Details", new { id });
    }
}

