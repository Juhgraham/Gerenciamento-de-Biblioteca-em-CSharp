namespace GerenciamentoDeBiblioteca.Models;

/// <summary>
/// Opções configuráveis do domínio da biblioteca carregadas do appsettings.json.
/// </summary>
public class BibliotecaOptions
{
    public const string SectionName = "Biblioteca";

    public decimal ValorMultaDiaria { get; set; } = 2.00m;
    public int PrazoPadraoEmprestimoDias { get; set; } = 14;
    public BibliotecarioPadraoOptions BibliotecarioPadrao { get; set; } = new();
}

/// <summary>
/// Credenciais do bibliotecário padrão utilizado no seed inicial.
/// </summary>
public class BibliotecarioPadraoOptions
{
    public string UserName { get; set; } = "admin";
    public string NomeCompleto { get; set; } = "Bibliotecário Administrador";
    public string Senha { get; set; } = "Admin@123";
}

