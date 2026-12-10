using System.ComponentModel.DataAnnotations;

namespace GerenciamentoDeBiblioteca.Models.InputModels;

/// <summary>
/// Dados de entrada para registro de um novo empréstimo de livro.
/// </summary>
public class EmprestimoInputModel
{
    [Display(Name = "Usuário")]
    [Required(ErrorMessage = "Selecione um usuário.")]
    public string UsuarioId { get; set; } = string.Empty;

    [Display(Name = "Livro")]
    [Required(ErrorMessage = "Selecione um livro.")]
    [Range(1, int.MaxValue, ErrorMessage = "Livro inválido.")]
    public int? LivroId { get; set; }

    [Display(Name = "Data do empréstimo")]
    [Required(ErrorMessage = "Informe a data do empréstimo.")]
    public DateOnly? DataEmprestimo { get; set; }

    [Display(Name = "Data prevista para devolução")]
    [Required(ErrorMessage = "Informe a data prevista para devolução.")]
    public DateOnly? DataPrevistaDevolucao { get; set; }
}

