namespace GerenciamentoDeBiblioteca.Models;

/// <summary>
/// Representa uma categoria utilizada para classificar os livros da biblioteca.
/// </summary>
public class Categoria
{
    public int CategoriaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }

    public List<Livro> Livros { get; set; } = new();
}

