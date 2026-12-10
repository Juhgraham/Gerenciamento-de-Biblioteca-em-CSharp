using System.Text.RegularExpressions;
using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Repositories;
using Microsoft.AspNetCore.Identity;

namespace GerenciamentoDeBiblioteca.Services;

/// <summary>
/// Implementação das regras de negócio para gerenciamento e acesso dos usuários leitores.
/// </summary>
public class UsuarioService
{
    private static readonly Regex TelefoneRegex = new(
        @"^\s*(?:\([1-9]{2}\)|[1-9]{2})\s?(?:9\d{4}|\d{4})-?\d{4}\s*$",
        RegexOptions.Compiled);

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly EmprestimoRepository _emprestimoRepository;

    public UsuarioService(
        UserManager<ApplicationUser> userManager,
        EmprestimoRepository emprestimoRepository)
    {
        _userManager = userManager;
        _emprestimoRepository = emprestimoRepository;
    }

    public async Task<List<UsuarioResumoViewModel>> ListarTodosAsync()
    {
        var usuarios = await _userManager.GetUsersInRoleAsync(Perfis.Usuario);
        var resumos = new List<UsuarioResumoViewModel>(usuarios.Count);

        foreach (var usuario in usuarios.OrderBy(u => u.NomeCompleto))
        {
            resumos.Add(new UsuarioResumoViewModel
            {
                Id = usuario.Id,
                NomeCompleto = usuario.NomeCompleto,
                Cpf = usuario.Cpf ?? usuario.UserName ?? string.Empty,
                Email = usuario.Email,
                Telefone = usuario.PhoneNumber,
                Ativo = usuario.Ativo,
                DataCadastro = usuario.DataCadastro,
                EmprestimosAtivos = await _emprestimoRepository.ContarAtivosPorUsuarioAsync(usuario.Id),
                TotalEmprestimos = await _emprestimoRepository.ContarTotalPorUsuarioAsync(usuario.Id)
            });
        }

        return resumos;
    }

    public async Task<List<ApplicationUser>> ListarAtivosAsync()
    {
        var usuarios = await _userManager.GetUsersInRoleAsync(Perfis.Usuario);
        return usuarios
            .Where(u => u.Ativo)
            .OrderBy(u => u.NomeCompleto)
            .ToList();
    }

    public async Task<ApplicationUser?> ObterPorIdAsync(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario is null)
        {
            return null;
        }

        return await _userManager.IsInRoleAsync(usuario, Perfis.Usuario)
            ? usuario
            : null;
    }

    public async Task<ResultadoOperacao<ApplicationUser>> CadastrarAsync(UsuarioInputModel input)
    {
        var cpf = NormalizarCpf(input.Cpf);
        if (cpf.Length != 11)
        {
            return ResultadoOperacao<ApplicationUser>.Falha("O CPF deve conter exatamente 11 dígitos numéricos.");
        }

        if (await _userManager.FindByNameAsync(cpf) is not null)
        {
            return ResultadoOperacao<ApplicationUser>.Falha("Já existe um usuário cadastrado com este CPF.");
        }

        var (telefoneValido, telefoneFormatado) = ValidarEFormatarTelefone(input.Telefone);
        if (!telefoneValido)
        {
            return ResultadoOperacao<ApplicationUser>.Falha(
                "Informe um telefone válido com DDD (ex.: (21) 98765-4321 ou 21987654321).");
        }

        var usuario = new ApplicationUser
        {
            UserName = cpf,
            NomeCompleto = input.NomeCompleto.Trim(),
            Cpf = cpf,
            Email = string.IsNullOrWhiteSpace(input.Email) ? null : input.Email.Trim(),
            PhoneNumber = telefoneFormatado,
            Ativo = true,
            DataCadastro = DateTime.Now
        };

        var createResult = await _userManager.CreateAsync(usuario);
        if (!createResult.Succeeded)
        {
            return ResultadoOperacao<ApplicationUser>.Falha(FormatarErrosIdentity(createResult));
        }

        var roleResult = await _userManager.AddToRoleAsync(usuario, Perfis.Usuario);
        if (!roleResult.Succeeded)
        {
            return ResultadoOperacao<ApplicationUser>.Falha(FormatarErrosIdentity(roleResult));
        }

        return ResultadoOperacao<ApplicationUser>.Ok(usuario);
    }

    public async Task<ResultadoOperacao> EditarAsync(string id, UsuarioInputModel input)
    {
        var usuario = await ObterPorIdAsync(id);
        if (usuario is null)
        {
            return ResultadoOperacao.Falha("Usuário não encontrado.");
        }

        var cpf = NormalizarCpf(input.Cpf);
        if (cpf.Length != 11)
        {
            return ResultadoOperacao.Falha("O CPF deve conter exatamente 11 dígitos numéricos.");
        }

        var existenteComCpf = await _userManager.FindByNameAsync(cpf);
        if (existenteComCpf is not null && existenteComCpf.Id != id)
        {
            return ResultadoOperacao.Falha("Já existe outro usuário cadastrado com este CPF.");
        }

        var (telefoneValido, telefoneFormatado) = ValidarEFormatarTelefone(input.Telefone);
        if (!telefoneValido)
        {
            return ResultadoOperacao.Falha(
                "Informe um telefone válido com DDD (ex.: (21) 98765-4321 ou 21987654321).");
        }

        usuario.NomeCompleto = input.NomeCompleto.Trim();
        usuario.Cpf = cpf;
        usuario.UserName = cpf;
        usuario.Email = string.IsNullOrWhiteSpace(input.Email) ? null : input.Email.Trim();
        usuario.PhoneNumber = telefoneFormatado;

        var updateResult = await _userManager.UpdateAsync(usuario);
        return updateResult.Succeeded
            ? ResultadoOperacao.Ok()
            : ResultadoOperacao.Falha(FormatarErrosIdentity(updateResult));
    }

    public async Task<ResultadoOperacao> DesativarAsync(string id)
    {
        var usuario = await ObterPorIdAsync(id);
        if (usuario is null)
        {
            return ResultadoOperacao.Falha("Usuário não encontrado.");
        }

        if (!usuario.Ativo)
        {
            return ResultadoOperacao.Falha("Este usuário já está desativado.");
        }

        if (await _emprestimoRepository.UsuarioPossuiEmprestimoAtivoAsync(id))
        {
            return ResultadoOperacao.Falha(
                "Não é possível desativar um usuário que possui empréstimos em aberto.");
        }

        usuario.Ativo = false;
        var result = await _userManager.UpdateAsync(usuario);

        return result.Succeeded
            ? ResultadoOperacao.Ok()
            : ResultadoOperacao.Falha(FormatarErrosIdentity(result));
    }

    public async Task<ResultadoOperacao> ReativarAsync(string id)
    {
        var usuario = await ObterPorIdAsync(id);
        if (usuario is null)
        {
            return ResultadoOperacao.Falha("Usuário não encontrado.");
        }

        if (usuario.Ativo)
        {
            return ResultadoOperacao.Falha("Este usuário já está ativo.");
        }

        usuario.Ativo = true;
        var result = await _userManager.UpdateAsync(usuario);

        return result.Succeeded
            ? ResultadoOperacao.Ok()
            : ResultadoOperacao.Falha(FormatarErrosIdentity(result));
    }

    public async Task<ResultadoOperacao<ApplicationUser>> ValidarAcessoLeitorAsync(string nomeCompleto, string cpf)
    {
        var cpfNormalizado = NormalizarCpf(cpf);
        if (cpfNormalizado.Length != 11)
        {
            return ResultadoOperacao<ApplicationUser>.Falha("Informe um CPF válido com 11 dígitos.");
        }

        var usuario = await _userManager.FindByNameAsync(cpfNormalizado);
        if (usuario is null || !await _userManager.IsInRoleAsync(usuario, Perfis.Usuario))
        {
            return ResultadoOperacao<ApplicationUser>.Falha("Nome ou CPF inválidos.");
        }

        if (!string.Equals(usuario.NomeCompleto.Trim(), nomeCompleto.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return ResultadoOperacao<ApplicationUser>.Falha("Nome ou CPF inválidos.");
        }

        if (!usuario.Ativo)
        {
            return ResultadoOperacao<ApplicationUser>.Falha(
                "Usuário desativado. Procure o bibliotecário para reativar seu cadastro.");
        }

        return ResultadoOperacao<ApplicationUser>.Ok(usuario);
    }

    private static (bool Valido, string? Formatado) ValidarEFormatarTelefone(string? telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
        {
            return (true, null);
        }

        if (!TelefoneRegex.IsMatch(telefone))
        {
            return (false, null);
        }

        var digitos = new string(telefone.Where(char.IsDigit).ToArray());
        var formatado = digitos.Length == 11
            ? $"({digitos[..2]}) {digitos[2..7]}-{digitos[7..]}"
            : $"({digitos[..2]}) {digitos[2..6]}-{digitos[6..]}";

        return (true, formatado);
    }

    private static string NormalizarCpf(string? cpf) =>
        new((cpf ?? string.Empty).Where(char.IsDigit).ToArray());

    private static string FormatarErrosIdentity(IdentityResult result) =>
        string.Join(" ", result.Errors.Select(e => e.Description));
}

