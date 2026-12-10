using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Usuarios;

[Authorize(Roles = Perfis.Bibliotecario)]
public class DesativarModel : PageModel
{
    private readonly UsuarioService _usuarioService;
    private readonly EmprestimoService _emprestimoService;

    public DesativarModel(
        UsuarioService usuarioService,
        EmprestimoService emprestimoService)
    {
        _usuarioService = usuarioService;
        _emprestimoService = emprestimoService;
    }

    public ApplicationUser Usuario { get; set; } = default!;
    public int EmprestimosAtivos { get; set; }
    public int TotalEmprestimos { get; set; }

    public async Task<IActionResult> OnGetAsync(string id)
    {
        if (!await CarregarDadosAsync(id))
        {
            return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string id)
    {
        var resultado = await _usuarioService.DesativarAsync(id);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            if (!await CarregarDadosAsync(id))
            {
                return NotFound();
            }

            return Page();
        }

        TempData["MensagemSucesso"] = "Usuário desativado com sucesso. O histórico de empréstimos foi preservado.";
        return RedirectToPage("./Index");
    }

    private async Task<bool> CarregarDadosAsync(string id)
    {
        var usuario = await _usuarioService.ObterPorIdAsync(id);
        if (usuario is null)
        {
            return false;
        }

        var emprestimos = await _emprestimoService.ListarPorUsuarioAsync(id);
        Usuario = usuario;
        EmprestimosAtivos = emprestimos.Count(e => !e.DataDevolucao.HasValue);
        TotalEmprestimos = emprestimos.Count;
        return true;
    }
}

