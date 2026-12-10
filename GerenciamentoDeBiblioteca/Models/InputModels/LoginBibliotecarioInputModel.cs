using System.ComponentModel.DataAnnotations;

namespace GerenciamentoDeBiblioteca.Models.InputModels;

/// <summary>
/// Dados de entrada para autenticação do bibliotecário por nome de usuário e senha.
/// </summary>
public class LoginBibliotecarioInputModel
{
    [Display(Name = "Nome de usuário")]
    [Required(ErrorMessage = "Informe o nome de usuário.")]
    public string NomeUsuario { get; set; } = string.Empty;

    [Display(Name = "Senha")]
    [Required(ErrorMessage = "Informe a senha.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;

    [Display(Name = "Manter conectado")]
    public bool LembrarMe { get; set; }
}

