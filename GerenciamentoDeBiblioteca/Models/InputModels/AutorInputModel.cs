using System.ComponentModel.DataAnnotations;

namespace GerenciamentoDeBiblioteca.Models.InputModels;

/// <summary>
/// Dados de entrada para cadastro e edição de autores.
/// </summary>
public class AutorInputModel
{
    [Display(Name = "Nome completo")]
    [Required(ErrorMessage = "Informe o nome do autor.")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Nacionalidade")]
    [StringLength(100, ErrorMessage = "A nacionalidade deve ter no máximo 100 caracteres.")]
    public string? Nacionalidade { get; set; }
}

