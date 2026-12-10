using System.ComponentModel.DataAnnotations;

namespace GerenciamentoDeBiblioteca.Models.InputModels;

/// <summary>
/// Dados de entrada para registro de devolução de um empréstimo.
/// </summary>
public class DevolucaoInputModel
{
    [Required(ErrorMessage = "Empréstimo inválido.")]
    public int EmprestimoId { get; set; }

    [Display(Name = "Data da devolução")]
    [Required(ErrorMessage = "Informe a data da devolução.")]
    public DateOnly? DataDevolucao { get; set; }
}

