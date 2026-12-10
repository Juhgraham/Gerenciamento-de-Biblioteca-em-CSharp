using GerenciamentoDeBiblioteca.Data;
using GerenciamentoDeBiblioteca.Models;
using GerenciamentoDeBiblioteca.Models.InputModels;
using GerenciamentoDeBiblioteca.Models.ViewModels;
using GerenciamentoDeBiblioteca.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace GerenciamentoDeBiblioteca.Services;

/// <summary>
/// Implementação das regras de negócio para empréstimos, devoluções, atrasos e multas.
/// </summary>
public class EmprestimoService
{
    private readonly EmprestimoRepository _emprestimoRepository;
    private readonly LivroRepository _livroRepository;
    private readonly MultaRepository _multaRepository;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly BibliotecaOptions _options;

    public EmprestimoService(
        EmprestimoRepository emprestimoRepository,
        LivroRepository livroRepository,
        MultaRepository multaRepository,
        UserManager<ApplicationUser> userManager,
        IOptions<BibliotecaOptions> options)
    {
        _emprestimoRepository = emprestimoRepository;
        _livroRepository = livroRepository;
        _multaRepository = multaRepository;
        _userManager = userManager;
        _options = options.Value;
    }

    public int ObterPrazoPadraoDias() => _options.PrazoPadraoEmprestimoDias;

    public decimal ObterValorMultaDiaria() => _options.ValorMultaDiaria;

    public async Task<List<EmprestimoViewModel>> ListarTodosAsync()
    {
        var emprestimos = await _emprestimoRepository.ListarTodosAsync();
        return emprestimos.Select(MapearViewModel).ToList();
    }

    public async Task<List<EmprestimoViewModel>> ListarPorUsuarioAsync(string usuarioId)
    {
        var emprestimos = await _emprestimoRepository.ListarPorUsuarioAsync(usuarioId);
        return emprestimos.Select(MapearViewModel).ToList();
    }

    public async Task<List<EmprestimoViewModel>> ListarAtrasosEMultasAsync(string? usuarioId = null)
    {
        var emprestimos = string.IsNullOrWhiteSpace(usuarioId)
            ? await _emprestimoRepository.ListarTodosAsync()
            : await _emprestimoRepository.ListarPorUsuarioAsync(usuarioId);

        return emprestimos
            .Select(MapearViewModel)
            .Where(vm => vm.Status == StatusEmprestimo.Atrasado || vm.MultaId.HasValue)
            .ToList();
    }

    public async Task<EmprestimoViewModel?> ObterPorIdAsync(int id, string? usuarioIdRestrito = null)
    {
        var emprestimo = await _emprestimoRepository.ObterPorIdAsync(id);
        if (emprestimo is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(usuarioIdRestrito) && emprestimo.UsuarioId != usuarioIdRestrito)
        {
            return null;
        }

        return MapearViewModel(emprestimo);
    }

    public async Task<ResultadoOperacao> RealizarEmprestimoAsync(EmprestimoInputModel input)
    {
        var usuario = await _userManager.FindByIdAsync(input.UsuarioId);
        if (usuario is null || !await _userManager.IsInRoleAsync(usuario, Perfis.Usuario))
        {
            return ResultadoOperacao.Falha("Usuário da biblioteca não encontrado.");
        }

        if (!usuario.Ativo)
        {
            return ResultadoOperacao.Falha("Não é possível realizar empréstimo para um usuário desativado.");
        }

        var livro = await _livroRepository.ObterPorIdAsync(input.LivroId!.Value, incluirRelacionamentos: false);
        if (livro is null || !livro.Ativo)
        {
            return ResultadoOperacao.Falha("Livro não encontrado ou indisponível no acervo.");
        }

        if (livro.QuantidadeDisponivel <= 0)
        {
            return ResultadoOperacao.Falha("Não há exemplares disponíveis deste livro para empréstimo.");
        }

        var dataEmprestimo = input.DataEmprestimo!.Value;
        var dataPrevista = input.DataPrevistaDevolucao!.Value;

        if (dataPrevista < dataEmprestimo)
        {
            return ResultadoOperacao.Falha("A data prevista para devolução não pode ser anterior à data do empréstimo.");
        }

        livro.QuantidadeDisponivel--;

        var emprestimo = new Emprestimo
        {
            UsuarioId = usuario.Id,
            LivroId = livro.LivroId,
            DataEmprestimo = dataEmprestimo,
            DataPrevistaDevolucao = dataPrevista
        };

        await _emprestimoRepository.AdicionarAsync(emprestimo);
        await _emprestimoRepository.SalvarAlteracoesAsync();

        return ResultadoOperacao.Ok();
    }

    public async Task<ResultadoOperacao<EmprestimoViewModel>> RegistrarDevolucaoAsync(DevolucaoInputModel input)
    {
        var emprestimo = await _emprestimoRepository.ObterPorIdAsync(input.EmprestimoId);
        if (emprestimo is null)
        {
            return ResultadoOperacao<EmprestimoViewModel>.Falha("Empréstimo não encontrado.");
        }

        if (emprestimo.EstaDevolvido)
        {
            return ResultadoOperacao<EmprestimoViewModel>.Falha("Este empréstimo já teve a devolução registrada.");
        }

        var dataDevolucao = input.DataDevolucao!.Value;
        if (dataDevolucao < emprestimo.DataEmprestimo)
        {
            return ResultadoOperacao<EmprestimoViewModel>.Falha(
                "A data de devolução não pode ser anterior à data do empréstimo.");
        }

        emprestimo.DataDevolucao = dataDevolucao;

        if (emprestimo.Livro is not null && emprestimo.Livro.Ativo)
        {
            emprestimo.Livro.QuantidadeDisponivel = Math.Min(
                emprestimo.Livro.QuantidadeTotal,
                emprestimo.Livro.QuantidadeDisponivel + 1);
        }

        var diasAtraso = Math.Max(0, dataDevolucao.DayNumber - emprestimo.DataPrevistaDevolucao.DayNumber);
        if (diasAtraso > 0)
        {
            var multa = new Multa
            {
                EmprestimoId = emprestimo.EmprestimoId,
                DiasAtraso = diasAtraso,
                Valor = Multa.CalcularValor(diasAtraso, _options.ValorMultaDiaria),
                Status = StatusMulta.Pendente
            };

            emprestimo.Multa = multa;
            await _multaRepository.AdicionarAsync(multa);
        }

        await _emprestimoRepository.SalvarAlteracoesAsync();
        return ResultadoOperacao<EmprestimoViewModel>.Ok(MapearViewModel(emprestimo));
    }

    public async Task<ResultadoOperacao> MarcarMultaComoPagaAsync(int multaId)
    {
        var multa = await _multaRepository.ObterPorIdAsync(multaId);
        if (multa is null)
        {
            return ResultadoOperacao.Falha("Multa não encontrada.");
        }

        if (multa.Status == StatusMulta.Paga)
        {
            return ResultadoOperacao.Falha("Esta multa já foi marcada como paga.");
        }

        multa.Status = StatusMulta.Paga;
        await _multaRepository.SalvarAlteracoesAsync();

        return ResultadoOperacao.Ok();
    }

    public async Task<DashboardViewModel> ObterDashboardBibliotecarioAsync()
    {
        var livros = await _livroRepository.ListarAsync(incluirInativos: false);
        var usuarios = await _userManager.GetUsersInRoleAsync(Perfis.Usuario);
        var emprestimos = (await _emprestimoRepository.ListarTodosAsync())
            .Select(MapearViewModel)
            .ToList();

        var multasPendentes = emprestimos.Where(e => e.PossuiMultaPendente).ToList();

        return new DashboardViewModel
        {
            TotalLivrosAtivos = livros.Count,
            TotalLivrosDisponiveis = livros.Count(l => l.QuantidadeDisponivel > 0),
            TotalUsuariosAtivos = usuarios.Count(u => u.Ativo),
            TotalEmprestimosAtivos = emprestimos.Count(e => !e.DataDevolucao.HasValue),
            TotalEmprestimosAtrasados = emprestimos.Count(e => e.Status == StatusEmprestimo.Atrasado),
            TotalMultasPendentes = multasPendentes.Count,
            ValorTotalMultasPendentes = multasPendentes.Sum(e => e.ValorMulta)
        };
    }

    public async Task<DashboardViewModel> ObterDashboardUsuarioAsync(string usuarioId)
    {
        var emprestimos = await ListarPorUsuarioAsync(usuarioId);
        var multasPendentes = emprestimos.Where(e => e.PossuiMultaPendente).ToList();

        return new DashboardViewModel
        {
            MeusEmprestimosAtivos = emprestimos.Count(e => !e.DataDevolucao.HasValue),
            MeusEmprestimosAtrasados = emprestimos.Count(e => e.Status == StatusEmprestimo.Atrasado),
            MeuTotalMultasPendentes = multasPendentes.Sum(e => e.ValorMulta)
        };
    }

    private EmprestimoViewModel MapearViewModel(Emprestimo emprestimo)
    {
        return new EmprestimoViewModel
        {
            EmprestimoId = emprestimo.EmprestimoId,
            LivroId = emprestimo.LivroId,
            LivroTitulo = emprestimo.Livro?.Titulo ?? string.Empty,
            LivroCapaUrl = emprestimo.Livro?.CapaUrl,
            UsuarioId = emprestimo.UsuarioId,
            UsuarioNome = emprestimo.Usuario?.NomeCompleto ?? string.Empty,
            UsuarioCpf = emprestimo.Usuario?.Cpf,
            DataEmprestimo = emprestimo.DataEmprestimo,
            DataPrevistaDevolucao = emprestimo.DataPrevistaDevolucao,
            DataDevolucao = emprestimo.DataDevolucao,
            Status = emprestimo.ObterStatus(),
            DiasAtraso = emprestimo.CalcularDiasAtraso(),
            ValorMulta = emprestimo.CalcularValorMulta(_options.ValorMultaDiaria),
            MultaId = emprestimo.Multa?.MultaId,
            StatusMulta = emprestimo.Multa?.Status
        };
    }
}

