namespace GerenciamentoDeBiblioteca.Models;

/// <summary>
/// Representa um livro do acervo da biblioteca e seu controle de exemplares.
/// </summary>
public class Livro
{
    public int LivroId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public int? AnoPublicacao { get; set; }
    public string? CapaUrl { get; set; }
    public string? Sinopse { get; set; }
    public int QuantidadeTotal { get; set; }
    public int QuantidadeDisponivel { get; set; }
    public bool Ativo { get; set; } = true;

    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }

    public List<Autor> Autores { get; set; } = new();
    public List<Emprestimo> Emprestimos { get; set; } = new();
}

