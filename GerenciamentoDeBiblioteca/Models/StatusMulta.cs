using System.ComponentModel.DataAnnotations;

namespace GerenciamentoDeBiblioteca.Models;

/// <summary>
/// Situação de pagamento de uma multa por atraso na devolução.
/// </summary>
public enum StatusMulta
{
    [Display(Name = "Pendente")]
    Pendente,

    [Display(Name = "Paga")]
    Paga
}

