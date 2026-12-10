namespace GerenciamentoDeBiblioteca.Extensions;

/// <summary>
/// Métodos de extensão auxiliares para formatação de CPF.
/// </summary>
public static class CpfExtensions
{
    public static string FormatarCpf(this string? cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
        {
            return "—";
        }

        var digitos = new string(cpf.Where(char.IsDigit).ToArray());
        return digitos.Length == 11
            ? $"{digitos[..3]}.{digitos[3..6]}.{digitos[6..9]}-{digitos[9..11]}"
            : cpf;
    }
}

