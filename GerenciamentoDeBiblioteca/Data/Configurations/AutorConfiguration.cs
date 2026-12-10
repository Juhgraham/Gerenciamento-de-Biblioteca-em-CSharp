using GerenciamentoDeBiblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GerenciamentoDeBiblioteca.Data.Configurations;

/// <summary>
/// Configuração Fluent API da tabela de autores.
/// </summary>
public class AutorConfiguration : IEntityTypeConfiguration<Autor>
{
    public void Configure(EntityTypeBuilder<Autor> builder)
    {
        builder.ToTable("autores");

        builder.HasKey(a => a.AutorId);

        builder.Property(a => a.AutorId)
            .HasColumnName("id_autor");

        builder.Property(a => a.Nome)
            .HasColumnName("nome")
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(a => a.Nacionalidade)
            .HasColumnName("nacionalidade")
            .HasMaxLength(100);
    }
}

