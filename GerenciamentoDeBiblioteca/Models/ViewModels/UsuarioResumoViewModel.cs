namespace GerenciamentoDeBiblioteca.Models.ViewModels;

/// <summary>
/// Resumo de um usuário leitor para exibição administrativa com contagem de empréstimos.
/// </summary>
public class UsuarioResumoViewModel
{
    public string Id { get; set; } = string.Empty;
    public string NomeCompleto { get; set; } = string.Empty;
    public string Cpf { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public bool Ativo { get; set; }
    public DateTime DataCadastro { get; set; }
    public int EmprestimosAtivos { get; set; }
    public int TotalEmprestimos { get; set; }
}

