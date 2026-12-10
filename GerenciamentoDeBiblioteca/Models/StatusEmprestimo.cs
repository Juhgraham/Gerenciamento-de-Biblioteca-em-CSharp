using System.ComponentModel.DataAnnotations;

namespace GerenciamentoDeBiblioteca.Models;

/// <summary>
/// Situação atual de um empréstimo para exibição e regras de domínio.
/// </summary>
public enum StatusEmprestimo
{
    [Display(Name = "Em aberto")]
    Ativo,

    [Display(Name = "Atrasado")]
    Atrasado,

    [Display(Name = "Devolvido")]
    Devolvido
}

