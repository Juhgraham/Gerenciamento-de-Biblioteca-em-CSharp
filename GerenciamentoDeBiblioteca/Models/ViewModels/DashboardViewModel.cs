namespace GerenciamentoDeBiblioteca.Models.ViewModels;

/// <summary>
/// Contadores consolidados para exibição no painel inicial por perfil de acesso.
/// </summary>
public class DashboardViewModel
{
    // Indicadores do Bibliotecário
    public int TotalLivrosAtivos { get; set; }
    public int TotalLivrosDisponiveis { get; set; }
    public int TotalUsuariosAtivos { get; set; }
    public int TotalEmprestimosAtivos { get; set; }
    public int TotalEmprestimosAtrasados { get; set; }
    public int TotalMultasPendentes { get; set; }
    public decimal ValorTotalMultasPendentes { get; set; }

    // Indicadores do Usuário da biblioteca
    public int MeusEmprestimosAtivos { get; set; }
    public int MeusEmprestimosAtrasados { get; set; }
    public decimal MeuTotalMultasPendentes { get; set; }
}

