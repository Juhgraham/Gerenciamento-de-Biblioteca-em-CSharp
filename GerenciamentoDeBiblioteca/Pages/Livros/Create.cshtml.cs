using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Models.Dtos;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GerenciamentoDeBiblioteca.Pages.Livros;

[Authorize(Roles = Perfis.Bibliotecario)]
public class CreateModel : PageModel
{
    private readonly LivroService _livroService;
    private readonly CategoriaService _categoriaService;
    private readonly AutorService _autorService;
    private readonly OpenLibraryService _openLibraryService;

    public CreateModel(
        LivroService livroService,
        CategoriaService categoriaService,
        AutorService autorService,
        OpenLibraryService openLibraryService)
    {
        _livroService = livroService;
        _categoriaService = categoriaService;
        _autorService = autorService;
        _openLibraryService = openLibraryService;
    }

    [BindProperty]
    public LivroInputModel LivroInput { get; set; } = new() { QuantidadeTotal = 1 };

    public string? TermoBusca { get; set; }
    public List<OpenLibraryLivroDto> ResultadosBusca { get; set; } = new();

    public SelectList Categorias { get; set; } = default!;
    public List<Autor> AutoresDisponiveis { get; set; } = new();
    public string? AvisoBuscaApi { get; set; }
    public bool BuscaApiSucesso { get; set; }

    public async Task OnGetAsync()
    {
        await CarregarListasAsync();
    }

    public async Task<IActionResult> OnPostBuscarApiAsync(string? termoBusca)
    {
        TermoBusca = termoBusca;
        await CarregarListasAsync();
        ModelState.Clear();
        GarantirQuantidadeMinimaSugerida();

        if (OpenLibraryService.PareceIsbn(termoBusca))
        {
            var resultadoIsbn = await _openLibraryService.BuscarPorIsbnAsync(termoBusca!);
            if (!resultadoIsbn.Sucesso || resultadoIsbn.Dados is null)
            {
                BuscaApiSucesso = false;
                AvisoBuscaApi = resultadoIsbn.MensagemErro ?? "Não foi possível consultar a Open Library.";
                return Page();
            }

            PreencherFormularioComLivroApi(resultadoIsbn.Dados);
            BuscaApiSucesso = true;
            AvisoBuscaApi = "Dados preenchidos a partir da Open Library! Confira as informações, selecione a categoria e informe a quantidade de exemplares.";
            return Page();
        }

        var resultadoTitulo = await _openLibraryService.BuscarPorTituloAsync(termoBusca ?? string.Empty, limite: 5);
        if (!resultadoTitulo.Sucesso || resultadoTitulo.Dados is null)
        {
            BuscaApiSucesso = false;
            AvisoBuscaApi = resultadoTitulo.MensagemErro ?? "Não foi possível consultar a Open Library.";
            return Page();
        }

        ResultadosBusca = resultadoTitulo.Dados;
        BuscaApiSucesso = true;
        AvisoBuscaApi = $"Encontramos {ResultadosBusca.Count} opção(ões) na Open Library. Clique em \"Selecionar\" para preencher o formulário.";
        return Page();
    }

    public async Task<IActionResult> OnPostSelecionarLivroApiAsync(
        string titulo,
        string? isbn,
        int? anoPublicacao,
        string? capaUrl,
        string? autores,
        string? workKey,
        string? termoBusca)
    {
        TermoBusca = termoBusca;
        await CarregarListasAsync();
        ModelState.Clear();
        GarantirQuantidadeMinimaSugerida();

        var sinopse = await _openLibraryService.BuscarSinopsePorWorkKeyAsync(workKey);

        var dto = new OpenLibraryLivroDto
        {
            Titulo = titulo,
            Isbn = isbn ?? string.Empty,
            AnoPublicacao = anoPublicacao,
            CapaUrl = capaUrl,
            Sinopse = sinopse,
            WorkKey = workKey,
            Autores = string.IsNullOrWhiteSpace(autores)
                ? new List<string>()
                : autores.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList()
        };

        PreencherFormularioComLivroApi(dto);
        BuscaApiSucesso = true;
        AvisoBuscaApi = "Livro selecionado! Confira os dados abaixo, escolha a categoria e informe a quantidade de exemplares.";
        return Page();
    }

    public async Task<IActionResult> OnPostCadastrarAsync()
    {
        if (!ModelState.IsValid)
        {
            await CarregarListasAsync();
            return Page();
        }

        var resultado = await _livroService.CadastrarAsync(LivroInput);
        if (!resultado.Sucesso)
        {
            ModelState.AddModelError(string.Empty, resultado.MensagemErro!);
            await CarregarListasAsync();
            return Page();
        }

        TempData["MensagemSucesso"] = $"Livro '{resultado.Dados!.Titulo}' cadastrado com sucesso!";
        return RedirectToPage("./Index");
    }

    private void PreencherFormularioComLivroApi(OpenLibraryLivroDto dto)
    {
        LivroInput.Titulo = dto.Titulo;
        LivroInput.Isbn = string.IsNullOrWhiteSpace(dto.Isbn) ? null : dto.Isbn;
        LivroInput.AnoPublicacao = dto.AnoPublicacao;
        LivroInput.CapaUrl = dto.CapaUrl;
        LivroInput.Sinopse = dto.Sinopse;

        var idsEncontrados = new List<int>();
        var nomesNovos = new List<string>();

        foreach (var nomeAutor in dto.Autores)
        {
            var autorExistente = AutoresDisponiveis.FirstOrDefault(a =>
                string.Equals(a.Nome.Trim(), nomeAutor.Trim(), StringComparison.OrdinalIgnoreCase));

            if (autorExistente is not null)
            {
                if (!idsEncontrados.Contains(autorExistente.AutorId))
                {
                    idsEncontrados.Add(autorExistente.AutorId);
                }
            }
            else
            {
                nomesNovos.Add(nomeAutor);
            }
        }

        LivroInput.AutorIds = idsEncontrados;
        LivroInput.NovosAutores = string.Join(", ", nomesNovos);
    }

    private void GarantirQuantidadeMinimaSugerida()
    {
        if (!LivroInput.QuantidadeTotal.HasValue || LivroInput.QuantidadeTotal.Value <= 0)
        {
            LivroInput.QuantidadeTotal = 1;
        }
    }

    private async Task CarregarListasAsync()
    {
        var categorias = await _categoriaService.ListarTodasAsync();
        Categorias = new SelectList(
            categorias,
            nameof(Categoria.CategoriaId),
            nameof(Categoria.Nome),
            LivroInput.CategoriaId);

        AutoresDisponiveis = await _autorService.ListarTodosAsync();
    }
}
