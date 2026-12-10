namespace GerenciamentoDeBiblioteca.Models.Dtos;

/// <summary>
/// Dados bibliográficos retornados pela consulta na Open Library API.
/// </summary>
public class OpenLibraryLivroDto
{
    public string Titulo { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public int? AnoPublicacao { get; set; }
    public string? CapaUrl { get; set; }
    public string? Sinopse { get; set; }
    public string? WorkKey { get; set; }
    public List<string> Autores { get; set; } = new();
}

