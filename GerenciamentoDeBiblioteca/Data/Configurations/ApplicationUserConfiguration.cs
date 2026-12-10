using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GerenciamentoDeBiblioteca.Data.Configurations;

/// <summary>
/// Configuração Fluent API para as propriedades estendidas de ApplicationUser.
/// </summary>
public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.NomeCompleto)
            .HasColumnName("nome_completo")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(u => u.Cpf)
            .HasColumnName("cpf")
            .HasMaxLength(11);

        builder.Property(u => u.Ativo)
            .HasColumnName("ativo")
            .HasDefaultValue(true);

        builder.Property(u => u.DataCadastro)
            .HasColumnName("data_cadastro");

        // Garante unicidade do CPF apenas para usuários que o possuem (leitores).
        builder.HasIndex(u => u.Cpf)
            .IsUnique()
            .HasFilter("[cpf] IS NOT NULL");
    }
}

