namespace GerenciamentoDeBiblioteca.Models;

/// <summary>
/// Representa a multa gerada por atraso na devolução de um empréstimo.
/// </summary>
public class Multa
{
    public int MultaId { get; set; }

    public int EmprestimoId { get; set; }
    public Emprestimo? Emprestimo { get; set; }

    public int DiasAtraso { get; set; }
    public decimal Valor { get; set; }
    public StatusMulta Status { get; set; } = StatusMulta.Pendente;

    /// <summary>
    /// Calcula o valor total da multa multiplicando os dias em atraso pelo valor diário.
    /// </summary>
    public static decimal CalcularValor(int diasAtraso, decimal valorMultaDiaria) =>
        Math.Max(0, diasAtraso) * valorMultaDiaria;
}

