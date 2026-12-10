using GerenciamentoDeBiblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GerenciamentoDeBiblioteca.Data.Configurations;

/// <summary>
/// Configuração Fluent API da tabela de multas vinculadas aos empréstimos.
/// </summary>
public class MultaConfiguration : IEntityTypeConfiguration<Multa>
{
    public void Configure(EntityTypeBuilder<Multa> builder)
    {
        builder.ToTable("multas");

        builder.HasKey(m => m.MultaId);

        builder.Property(m => m.MultaId)
            .HasColumnName("id_multa");

        builder.Property(m => m.EmprestimoId)
            .HasColumnName("id_emprestimo")
            .IsRequired();

        builder.Property(m => m.DiasAtraso)
            .HasColumnName("dias_atraso")
            .IsRequired();

        builder.Property(m => m.Valor)
            .HasColumnName("valor")
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(m => m.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(15)
            .IsRequired();

        builder.HasOne(m => m.Emprestimo)
            .WithOne(e => e.Multa)
            .HasForeignKey<Multa>(m => m.EmprestimoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => m.EmprestimoId)
            .IsUnique();
    }
}

