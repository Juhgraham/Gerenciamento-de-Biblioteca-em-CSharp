using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace GerenciamentoDeBiblioteca.Extensions;

/// <summary>
/// Métodos de extensão auxiliares para enums.
/// </summary>
public static class EnumExtensions
{
    public static string GetDisplayName(this Enum enumValue)
    {
        var memberInfo = enumValue.GetType()
            .GetMember(enumValue.ToString())
            .FirstOrDefault();

        var displayAttribute = memberInfo?
            .GetCustomAttribute<DisplayAttribute>();

        return displayAttribute?.GetName() ?? enumValue.ToString();
    }
}

