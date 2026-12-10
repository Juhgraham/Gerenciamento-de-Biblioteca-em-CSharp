using System.ComponentModel.DataAnnotations;

namespace GerenciamentoDeBiblioteca.Models.InputModels;

/// <summary>
/// Dados de entrada para autenticação do usuário leitor por nome completo e CPF.
/// </summary>
public class LoginUsuarioInputModel
{
    [Display(Name = "Nome completo")]
    [Required(ErrorMessage = "Informe seu nome completo.")]
    public string NomeCompleto { get; set; } = string.Empty;

    [Display(Name = "CPF")]
    [Required(ErrorMessage = "Informe seu CPF.")]
    [StringLength(14, ErrorMessage = "O CPF deve ter no máximo 14 caracteres.")]
    public string Cpf { get; set; } = string.Empty;
}

