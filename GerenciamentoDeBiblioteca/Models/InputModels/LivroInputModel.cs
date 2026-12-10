using System.ComponentModel.DataAnnotations;

namespace GerenciamentoDeBiblioteca.Models.InputModels;

/// <summary>
/// Dados de entrada para cadastro e edição de livros no acervo.
/// </summary>
public class LivroInputModel
{
    [Display(Name = "Título")]
    [Required(ErrorMessage = "Informe o título do livro.")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Display(Name = "ISBN")]
    [StringLength(20, ErrorMessage = "O ISBN deve ter no máximo 20 caracteres.")]
    public string? Isbn { get; set; }

    [Display(Name = "Ano de publicação")]
    [Range(1000, 2100, ErrorMessage = "Informe um ano de publicação válido.")]
    public int? AnoPublicacao { get; set; }

    [Display(Name = "URL da capa")]
    [StringLength(500, ErrorMessage = "A URL da capa deve ter no máximo 500 caracteres.")]
    [Url(ErrorMessage = "Informe uma URL válida para a capa.")]
    public string? CapaUrl { get; set; }

    [Display(Name = "Sinopse")]
    [StringLength(2000, ErrorMessage = "A sinopse deve ter no máximo 2000 caracteres.")]
    public string? Sinopse { get; set; }

    [Display(Name = "Quantidade total de exemplares")]
    [Required(ErrorMessage = "Informe a quantidade total de exemplares.")]
    [Range(0, 10000, ErrorMessage = "A quantidade deve estar entre 0 e 10000.")]
    public int? QuantidadeTotal { get; set; }

    [Display(Name = "Categoria")]
    [Required(ErrorMessage = "Selecione uma categoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "Categoria inválida.")]
    public int? CategoriaId { get; set; }

    [Display(Name = "Autores cadastrados")]
    public List<int> AutorIds { get; set; } = new();

    [Display(Name = "Novos autores (separados por vírgula)")]
    [StringLength(300, ErrorMessage = "O campo de novos autores deve ter no máximo 300 caracteres.")]
    public string? NovosAutores { get; set; }
}

