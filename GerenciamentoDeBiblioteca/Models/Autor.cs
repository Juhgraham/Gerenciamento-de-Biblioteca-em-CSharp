namespace GerenciamentoDeBiblioteca.Models;

/// <summary>
/// Representa um autor cadastrado no acervo.
/// </summary>
public class Autor
{
    public int AutorId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Nacionalidade { get; set; }

    public List<Livro> Livros { get; set; } = new();
}

