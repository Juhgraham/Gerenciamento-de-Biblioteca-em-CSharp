namespace GerenciamentoDeBiblioteca.Models;

/// <summary>
/// Representa o resultado padrão de uma operação de serviço sem payload.
/// </summary>
public class ResultadoOperacao
{
    public bool Sucesso { get; init; }
    public string? MensagemErro { get; init; }

    public static ResultadoOperacao Ok() => new() { Sucesso = true };

    public static ResultadoOperacao Falha(string mensagemErro) => new()
    {
        Sucesso = false,
        MensagemErro = mensagemErro
    };
}

/// <summary>
/// Representa o resultado padrão de uma operação de serviço com payload.
/// </summary>
public class ResultadoOperacao<T>
{
    public bool Sucesso { get; init; }
    public T? Dados { get; init; }
    public string? MensagemErro { get; init; }

    public static ResultadoOperacao<T> Ok(T dados) => new()
    {
        Sucesso = true,
        Dados = dados
    };

    public static ResultadoOperacao<T> Falha(string mensagemErro) => new()
    {
        Sucesso = false,
        MensagemErro = mensagemErro
    };
}

