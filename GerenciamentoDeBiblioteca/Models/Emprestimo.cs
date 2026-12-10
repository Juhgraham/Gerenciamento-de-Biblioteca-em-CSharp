using GerenciamentoDeBiblioteca.Data;

namespace GerenciamentoDeBiblioteca.Models;

/// <summary>
/// Representa um empréstimo de livro realizado para um usuário da biblioteca.
/// </summary>
public class Emprestimo
{
    public int EmprestimoId { get; set; }

    public int LivroId { get; set; }
    public Livro? Livro { get; set; }

    public string UsuarioId { get; set; } = string.Empty;
    public ApplicationUser? Usuario { get; set; }

    public DateOnly DataEmprestimo { get; set; }
    public DateOnly DataPrevistaDevolucao { get; set; }
    public DateOnly? DataDevolucao { get; set; }

    // Permanece null quando a devolução ocorre dentro do prazo ou antes de gerar multa.
    public Multa? Multa { get; set; }

    public bool EstaDevolvido => DataDevolucao.HasValue;

    /// <summary>
    /// Retorna os dias de atraso registrados na multa/devolução ou calculados até a data de referência.
    /// </summary>
    public int CalcularDiasAtraso(DateOnly? dataReferencia = null)
    {
        if (DataDevolucao.HasValue)
        {
            return Multa?.DiasAtraso
                ?? Math.Max(0, DataDevolucao.Value.DayNumber - DataPrevistaDevolucao.DayNumber);
        }

        var referencia = dataReferencia ?? DateOnly.FromDateTime(DateTime.Today);
        return Math.Max(0, referencia.DayNumber - DataPrevistaDevolucao.DayNumber);
    }

    /// <summary>
    /// Retorna o valor da multa registrada ou o valor calculado dinamicamente enquanto em aberto.
    /// </summary>
    public decimal CalcularValorMulta(decimal valorMultaDiaria, DateOnly? dataReferencia = null)
    {
        if (Multa is not null)
        {
            return Multa.Valor;
        }

        if (DataDevolucao.HasValue)
        {
            return 0m;
        }

        return Multa.CalcularValor(CalcularDiasAtraso(dataReferencia), valorMultaDiaria);
    }

    /// <summary>
    /// Determina a situação atual do empréstimo com base na devolução e no prazo previsto.
    /// </summary>
    public StatusEmprestimo ObterStatus(DateOnly? dataReferencia = null)
    {
        if (DataDevolucao.HasValue)
        {
            return StatusEmprestimo.Devolvido;
        }

        return CalcularDiasAtraso(dataReferencia) > 0
            ? StatusEmprestimo.Atrasado
            : StatusEmprestimo.Ativo;
    }
}
