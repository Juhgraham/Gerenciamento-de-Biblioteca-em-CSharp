using GerenciamentoDeBiblioteca.Models;
using Microsoft.AspNetCore.Identity;

namespace GerenciamentoDeBiblioteca.Data;

/// <summary>
/// Usuário do Identity compartilhado entre Bibliotecários e Usuários da biblioteca.
/// </summary>
public class ApplicationUser : IdentityUser
{
    public string NomeCompleto { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime DataCadastro { get; set; } = DateTime.Now;

    public List<Emprestimo> Emprestimos { get; set; } = new();
}

