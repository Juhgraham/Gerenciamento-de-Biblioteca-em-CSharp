using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Extensions;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GerenciamentoDeBiblioteca.Pages.Emprestimos;

[Authorize(Roles = Perfis.Bibliotecario)]
public class CreateModel : PageModel
{
    private readonly EmprestimoService _emprestimoService;
    private readonly LivroService _livroService;
    private readonly UsuarioService _usuarioService;

    public CreateModel(
        EmprestimoService emprestimoService,
        LivroService livroService,
        UsuarioService usuarioService)
    {
        _emprestimoService = emprestimoService;
        _livroService = livroService;
        _usuarioService = usuarioService;
    }

    [BindProperty]
    public EmprestimoInputModel EmprestimoInput { get; set; } = new();

    public SelectList UsuariosAtivos { get; set; } = default!;
    public SelectList LivrosDisponiveis { get; set; } = default!;
    public int PrazoPadraoDias { get; set; }

    public async Task OnGetAsync(int? livroId = null)
    {
        PrazoPadraoDias = _emprestimoService.ObterPrazoPadraoDias();
        var hoje = DateOnly.FromDateTime(DateTime.Today);

        EmprestimoInput = new EmprestimoInputModel
        {
            LivroId = livroId,
            DataEmprestimo = hoje,
            DataPrevistaDevolucao = hoje.AddDays(PrazoPadraoDias)
        };

        await CarregarListasAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        PrazoPadraoDias = _emprestimoService.ObterPrazoPadraoDias();

        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        var resultado = await _emprestimoService.RealizarEmprestimoAsync(EmprestimoInput);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            await CarregarListasAsync();
            return Page();
        }

        TempData["MensagemSucesso"] = "Empréstimo registrado com sucesso!";
        return RedirectToPage("./Index");
    }

    private async Task CarregarListasAsync()
    {
        var usuarios = await _usuarioService.ListarAtivosAsync();
        var itensUsuarios = usuarios
            .Select(u => new
            {
                u.Id,
                Texto = $"{u.NomeCompleto} — {u.Cpf.FormatarCpf()}"
            })
            .ToList();

        UsuariosAtivos = new SelectList(itensUsuarios, "Id", "Texto", EmprestimoInput.UsuarioId);

        var livros = await _livroService.PesquisarAsync(apenasDisponiveis: true, incluirInativos: false);
        var itensLivros = livros
            .Select(l => new
            {
                l.LivroId,
                Texto = $"{l.Titulo} ({l.QuantidadeDisponivel} disp.)"
            })
            .ToList();

        LivrosDisponiveis = new SelectList(itensLivros, "LivroId", "Texto", EmprestimoInput.LivroId);
    }
}

