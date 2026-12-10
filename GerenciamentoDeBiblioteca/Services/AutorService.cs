using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Repositories;

namespace GerenciamentoDeBiblioteca.Services;

/// <summary>
/// Implementação das regras de negócio para autores.
/// </summary>
public class AutorService
{
    private readonly AutorRepository _autorRepository;

    public AutorService(AutorRepository autorRepository)
    {
        _autorRepository = autorRepository;
    }

    public async Task<List<Autor>> ListarTodosAsync(bool incluirLivros = false)
    {
        return await _autorRepository.ListarTodosAsync(incluirLivros);
    }

    public async Task<Autor?> ObterDetalhesAsync(int id)
    {
        return await _autorRepository.ObterPorIdAsync(id, incluirLivros: true);
    }

    public async Task<ResultadoOperacao<Autor>> CadastrarAsync(AutorInputModel input)
    {
        var nomeLimpo = input.Nome.Trim();
        var existente = await _autorRepository.ObterPorNomeAsync(nomeLimpo);
        if (existente is not null)
        {
            return ResultadoOperacao<Autor>.Falha($"Já existe um autor cadastrado com o nome '{existente.Nome}'.");
        }

        var autor = new Autor
        {
            Nome = nomeLimpo,
            Nacionalidade = string.IsNullOrWhiteSpace(input.Nacionalidade) ? null : input.Nacionalidade.Trim()
        };

        await _autorRepository.AdicionarAsync(autor);
        await _autorRepository.SalvarAlteracoesAsync();

        return ResultadoOperacao<Autor>.Ok(autor);
    }

    public async Task<ResultadoOperacao> EditarAsync(int id, AutorInputModel input)
    {
        var autor = await _autorRepository.ObterPorIdAsync(id);
        if (autor is null)
        {
            return ResultadoOperacao.Falha("Autor não encontrado.");
        }

        var nomeLimpo = input.Nome.Trim();
        var duplicado = await _autorRepository.ObterPorNomeAsync(nomeLimpo);
        if (duplicado is not null && duplicado.AutorId != id)
        {
            return ResultadoOperacao.Falha($"Já existe outro autor cadastrado com o nome '{duplicado.Nome}'.");
        }

        autor.Nome = nomeLimpo;
        autor.Nacionalidade = string.IsNullOrWhiteSpace(input.Nacionalidade) ? null : input.Nacionalidade.Trim();

        await _autorRepository.SalvarAlteracoesAsync();
        return ResultadoOperacao.Ok();
    }
}

