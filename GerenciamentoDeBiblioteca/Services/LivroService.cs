using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Repositories;

namespace GerenciamentoDeBiblioteca.Services;

/// <summary>
/// Implementação das regras de negócio para o acervo de livros.
/// </summary>
public class LivroService
{
    private readonly LivroRepository _livroRepository;
    private readonly AutorRepository _autorRepository;
    private readonly CategoriaRepository _categoriaRepository;

    public LivroService(
        LivroRepository livroRepository,
        AutorRepository autorRepository,
        CategoriaRepository categoriaRepository)
    {
        _livroRepository = livroRepository;
        _autorRepository = autorRepository;
        _categoriaRepository = categoriaRepository;
    }

    public async Task<List<Livro>> PesquisarAsync(
        string? titulo = null,
        string? autor = null,
        int? categoriaId = null,
        bool apenasDisponiveis = false,
        bool incluirInativos = false)
    {
        return await _livroRepository.ListarAsync(titulo, autor, categoriaId, apenasDisponiveis, incluirInativos);
    }

    public async Task<Livro?> ObterDetalhesAsync(int id)
    {
        return await _livroRepository.ObterPorIdAsync(id, incluirRelacionamentos: true);
    }

    public async Task<ResultadoOperacao<Livro>> CadastrarAsync(LivroInputModel input)
    {
        var isbnNormalizado = NormalizarIsbn(input.Isbn);
        if (isbnNormalizado is not null && await _livroRepository.ExisteIsbnAsync(isbnNormalizado))
        {
            return ResultadoOperacao<Livro>.Falha($"Já existe um livro cadastrado com o ISBN '{isbnNormalizado}'.");
        }

        var categoria = await _categoriaRepository.ObterPorIdAsync(input.CategoriaId!.Value);
        if (categoria is null)
        {
            return ResultadoOperacao<Livro>.Falha("A categoria selecionada não foi encontrada.");
        }

        var autores = await ResolverAutoresAsync(input.AutorIds, input.NovosAutores);
        if (autores.Count == 0)
        {
            return ResultadoOperacao<Livro>.Falha("Selecione ou informe pelo menos um autor para o livro.");
        }

        var quantidadeTotal = input.QuantidadeTotal!.Value;

        var livro = new Livro
        {
            Titulo = input.Titulo.Trim(),
            Isbn = isbnNormalizado,
            AnoPublicacao = input.AnoPublicacao,
            CapaUrl = string.IsNullOrWhiteSpace(input.CapaUrl) ? null : input.CapaUrl.Trim(),
            Sinopse = string.IsNullOrWhiteSpace(input.Sinopse) ? null : input.Sinopse.Trim(),
            QuantidadeTotal = quantidadeTotal,
            QuantidadeDisponivel = quantidadeTotal,
            Ativo = true,
            CategoriaId = categoria.CategoriaId,
            Autores = autores
        };

        await _livroRepository.AdicionarAsync(livro);
        await _livroRepository.SalvarAlteracoesAsync();

        return ResultadoOperacao<Livro>.Ok(livro);
    }

    public async Task<ResultadoOperacao> EditarAsync(int id, LivroInputModel input)
    {
        var livro = await _livroRepository.ObterPorIdAsync(id, incluirRelacionamentos: true);
        if (livro is null)
        {
            return ResultadoOperacao.Falha("Livro não encontrado.");
        }

        var isbnNormalizado = NormalizarIsbn(input.Isbn);
        if (isbnNormalizado is not null && await _livroRepository.ExisteIsbnAsync(isbnNormalizado, ignorarLivroId: id))
        {
            return ResultadoOperacao.Falha($"Já existe outro livro cadastrado com o ISBN '{isbnNormalizado}'.");
        }

        var categoria = await _categoriaRepository.ObterPorIdAsync(input.CategoriaId!.Value);
        if (categoria is null)
        {
            return ResultadoOperacao.Falha("A categoria selecionada não foi encontrada.");
        }

        var autores = await ResolverAutoresAsync(input.AutorIds, input.NovosAutores);
        if (autores.Count == 0)
        {
            return ResultadoOperacao.Falha("Selecione ou informe pelo menos um autor para o livro.");
        }

        var emprestimosAtivos = await _livroRepository.ContarEmprestimosAtivosAsync(id);
        var novaQuantidadeTotal = input.QuantidadeTotal!.Value;

        if (novaQuantidadeTotal < emprestimosAtivos)
        {
            return ResultadoOperacao.Falha(
                $"Não é possível reduzir a quantidade total para {novaQuantidadeTotal}, pois há {emprestimosAtivos} exemplar(es) emprestado(s) no momento.");
        }

        livro.Titulo = input.Titulo.Trim();
        livro.Isbn = isbnNormalizado;
        livro.AnoPublicacao = input.AnoPublicacao;
        livro.CapaUrl = string.IsNullOrWhiteSpace(input.CapaUrl) ? null : input.CapaUrl.Trim();
        livro.Sinopse = string.IsNullOrWhiteSpace(input.Sinopse) ? null : input.Sinopse.Trim();
        livro.CategoriaId = categoria.CategoriaId;
        livro.QuantidadeTotal = novaQuantidadeTotal;
        livro.QuantidadeDisponivel = livro.Ativo ? novaQuantidadeTotal - emprestimosAtivos : 0;

        livro.Autores.Clear();
        livro.Autores.AddRange(autores);

        await _livroRepository.SalvarAlteracoesAsync();
        return ResultadoOperacao.Ok();
    }

    public async Task<ResultadoOperacao<string>> ExcluirOuDesativarAsync(int id)
    {
        var livro = await _livroRepository.ObterPorIdAsync(id, incluirRelacionamentos: false);
        if (livro is null)
        {
            return ResultadoOperacao<string>.Falha("Livro não encontrado.");
        }

        if (await _livroRepository.PossuiEmprestimoAtivoAsync(id))
        {
            return ResultadoOperacao<string>.Falha(
                "Não é possível excluir um livro que possui empréstimos em aberto.");
        }

        if (await _livroRepository.PossuiQualquerEmprestimoAsync(id))
        {
            livro.Ativo = false;
            livro.QuantidadeDisponivel = 0;
            await _livroRepository.SalvarAlteracoesAsync();

            return ResultadoOperacao<string>.Ok(
                "O livro possui histórico de empréstimos e foi desativado para preservar os registros.");
        }

        _livroRepository.Remover(livro);
        await _livroRepository.SalvarAlteracoesAsync();

        return ResultadoOperacao<string>.Ok("Livro excluído definitivamente do acervo.");
    }

    public async Task<ResultadoOperacao> ReativarAsync(int id)
    {
        var livro = await _livroRepository.ObterPorIdAsync(id, incluirRelacionamentos: false);
        if (livro is null)
        {
            return ResultadoOperacao.Falha("Livro não encontrado.");
        }

        var emprestimosAtivos = await _livroRepository.ContarEmprestimosAtivosAsync(id);
        livro.Ativo = true;
        livro.QuantidadeDisponivel = Math.Max(0, livro.QuantidadeTotal - emprestimosAtivos);

        await _livroRepository.SalvarAlteracoesAsync();
        return ResultadoOperacao.Ok();
    }

    private async Task<List<Autor>> ResolverAutoresAsync(IEnumerable<int>? autorIds, string? novosAutores)
    {
        var resultado = new List<Autor>();
        var nomesVistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (autorIds is not null)
        {
            var autoresExistentes = await _autorRepository.ObterPorIdsAsync(autorIds);
            foreach (var autor in autoresExistentes)
            {
                if (nomesVistos.Add(autor.Nome.Trim()))
                {
                    resultado.Add(autor);
                }
            }
        }

        if (!string.IsNullOrWhiteSpace(novosAutores))
        {
            var nomes = novosAutores
                .Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var nome in nomes)
            {
                if (!nomesVistos.Add(nome))
                {
                    continue;
                }

                var autorExistente = await _autorRepository.ObterPorNomeAsync(nome);
                if (autorExistente is not null)
                {
                    resultado.Add(autorExistente);
                }
                else
                {
                    var novoAutor = new Autor { Nome = nome };
                    await _autorRepository.AdicionarAsync(novoAutor);
                    resultado.Add(novoAutor);
                }
            }
        }

        return resultado;
    }

    private static string? NormalizarIsbn(string? isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
        {
            return null;
        }

        var limpo = new string(isbn
            .Where(c => char.IsLetterOrDigit(c))
            .ToArray())
            .ToUpperInvariant();

        return string.IsNullOrEmpty(limpo) ? null : limpo;
    }
}

