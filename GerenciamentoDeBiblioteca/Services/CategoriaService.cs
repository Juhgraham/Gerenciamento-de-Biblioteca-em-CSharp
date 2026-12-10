using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Repositories;

namespace GerenciamentoDeBiblioteca.Services;

/// <summary>
/// Implementação das regras de negócio para categorias.
/// </summary>
public class CategoriaService
{
    private readonly CategoriaRepository _categoriaRepository;

    public CategoriaService(CategoriaRepository categoriaRepository)
    {
        _categoriaRepository = categoriaRepository;
    }

    public async Task<List<Categoria>> ListarTodasAsync(bool incluirLivros = false)
    {
        return await _categoriaRepository.ListarTodasAsync(incluirLivros);
    }

    public async Task<Categoria?> ObterDetalhesAsync(int id)
    {
        return await _categoriaRepository.ObterPorIdAsync(id, incluirLivros: true);
    }

    public async Task<ResultadoOperacao<Categoria>> CadastrarAsync(CategoriaInputModel input)
    {
        var nomeLimpo = input.Nome.Trim();
        if (await _categoriaRepository.ExisteNomeAsync(nomeLimpo))
        {
            return ResultadoOperacao<Categoria>.Falha($"Já existe uma categoria cadastrada com o nome '{nomeLimpo}'.");
        }

        var categoria = new Categoria
        {
            Nome = nomeLimpo,
            Descricao = string.IsNullOrWhiteSpace(input.Descricao) ? null : input.Descricao.Trim()
        };

        await _categoriaRepository.AdicionarAsync(categoria);
        await _categoriaRepository.SalvarAlteracoesAsync();

        return ResultadoOperacao<Categoria>.Ok(categoria);
    }

    public async Task<ResultadoOperacao> EditarAsync(int id, CategoriaInputModel input)
    {
        var categoria = await _categoriaRepository.ObterPorIdAsync(id);
        if (categoria is null)
        {
            return ResultadoOperacao.Falha("Categoria não encontrada.");
        }

        var nomeLimpo = input.Nome.Trim();
        if (await _categoriaRepository.ExisteNomeAsync(nomeLimpo, ignorarCategoriaId: id))
        {
            return ResultadoOperacao.Falha($"Já existe outra categoria cadastrada com o nome '{nomeLimpo}'.");
        }

        categoria.Nome = nomeLimpo;
        categoria.Descricao = string.IsNullOrWhiteSpace(input.Descricao) ? null : input.Descricao.Trim();

        await _categoriaRepository.SalvarAlteracoesAsync();
        return ResultadoOperacao.Ok();
    }

    public async Task<ResultadoOperacao> ExcluirAsync(int id)
    {
        var categoria = await _categoriaRepository.ObterPorIdAsync(id);
        if (categoria is null)
        {
            return ResultadoOperacao.Falha("Categoria não encontrada.");
        }

        if (await _categoriaRepository.PossuiLivrosAsync(id))
        {
            return ResultadoOperacao.Falha(
                "Não é possível excluir uma categoria que possui livros associados.");
        }

        _categoriaRepository.Remover(categoria);
        await _categoriaRepository.SalvarAlteracoesAsync();

        return ResultadoOperacao.Ok();
    }
}

