namespace GerenciamentoDeBiblioteca.Models.ViewModels;

/// <summary>
/// Modelo de visualização de empréstimo com situação, atraso e multa calculados.
/// </summary>
public class EmprestimoViewModel
{
    public int EmprestimoId { get; set; }
    public int LivroId { get; set; }
    public string LivroTitulo { get; set; } = string.Empty;
    public string? LivroCapaUrl { get; set; }
    public string UsuarioId { get; set; } = string.Empty;
    public string UsuarioNome { get; set; } = string.Empty;
    public string? UsuarioCpf { get; set; }

    public DateOnly DataEmprestimo { get; set; }
    public DateOnly DataPrevistaDevolucao { get; set; }
    public DateOnly? DataDevolucao { get; set; }

    public StatusEmprestimo Status { get; set; }
    public int DiasAtraso { get; set; }
    public decimal ValorMulta { get; set; }

    public int? MultaId { get; set; }
    public StatusMulta? StatusMulta { get; set; }

    public bool PossuiMultaPendente =>
        StatusMulta == Models.StatusMulta.Pendente || (Status == StatusEmprestimo.Atrasado && ValorMulta > 0);
}

