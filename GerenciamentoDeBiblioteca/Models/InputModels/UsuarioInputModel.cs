using System.ComponentModel.DataAnnotations;

namespace GerenciamentoDeBiblioteca.Models.InputModels;

/// <summary>
/// Dados de entrada para cadastro e edição de usuários leitores pelo bibliotecário.
/// </summary>
public class UsuarioInputModel
{
    [Display(Name = "Nome completo")]
    [Required(ErrorMessage = "Informe o nome completo do usuário.")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
    public string NomeCompleto { get; set; } = string.Empty;

    [Display(Name = "CPF")]
    [Required(ErrorMessage = "Informe o CPF do usuário.")]
    [StringLength(14, ErrorMessage = "O CPF deve ter no máximo 14 caracteres.")]
    public string Cpf { get; set; } = string.Empty;

    [Display(Name = "E-mail")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [StringLength(100, ErrorMessage = "O e-mail deve ter no máximo 100 caracteres.")]
    public string? Email { get; set; }

    [Display(Name = "Telefone")]
    [StringLength(20, ErrorMessage = "O telefone deve ter no máximo 20 caracteres.")]
    [RegularExpression(
        @"^\s*(?:\([1-9]{2}\)|[1-9]{2})\s?(?:9\d{4}|\d{4})-?\d{4}\s*$",
        ErrorMessage = "Informe um telefone válido com DDD (ex.: (21) 98765-4321 ou 21987654321).")]
    public string? Telefone { get; set; }
}

