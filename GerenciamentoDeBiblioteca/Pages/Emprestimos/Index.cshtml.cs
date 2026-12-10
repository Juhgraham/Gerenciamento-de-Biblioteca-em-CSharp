using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GerenciamentoDeBiblioteca.Pages.Emprestimos;

[Authorize(Roles = Perfis.Bibliotecario)]
public class IndexModel : PageModel
{
    private readonly EmprestimoService _emprestimoService;

    public IndexModel(EmprestimoService emprestimoService)
    {
        _emprestimoService = emprestimoService;
    }

    [BindProperty(SupportsGet = true)]
    public string? Situacao { get; set; }

    public List<EmprestimoViewModel> Emprestimos { get; set; } = new();

    public async Task OnGetAsync()
    {
        var todos = await _emprestimoService.ListarTodosAsync();

        Emprestimos = (Situacao ?? "todos").ToLowerInvariant() switch
        {
            "ativos" => todos.Where(e => e.Status == StatusEmprestimo.Ativo).ToList(),
            "atrasados" => todos.Where(e => e.Status == StatusEmprestimo.Atrasado).ToList(),
            "devolvidos" => todos.Where(e => e.Status == StatusEmprestimo.Devolvido).ToList(),
            _ => todos
        };
    }
}

