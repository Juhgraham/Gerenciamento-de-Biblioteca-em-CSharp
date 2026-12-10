using GerenciamentoDeBiblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GerenciamentoDeBiblioteca.Data.Configurations;

/// <summary>
/// Configuração Fluent API da tabela de livros e seu relacionamento N:N com autores.
/// </summary>
public class LivroConfiguration : IEntityTypeConfiguration<Livro>
{
    public void Configure(EntityTypeBuilder<Livro> builder)
    {
        builder.ToTable("livros");

        builder.HasKey(l => l.LivroId);

        builder.Property(l => l.LivroId)
            .HasColumnName("id_livro");

        builder.Property(l => l.Titulo)
            .HasColumnName("titulo")
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(l => l.Isbn)
            .HasColumnName("isbn")
            .HasMaxLength(20);

        builder.HasIndex(l => l.Isbn)
            .IsUnique()
            .HasFilter("[isbn] IS NOT NULL");

        builder.Property(l => l.AnoPublicacao)
            .HasColumnName("ano_publicacao");

        builder.Property(l => l.CapaUrl)
            .HasColumnName("capa_url")
            .HasMaxLength(500);

        builder.Property(l => l.Sinopse)
            .HasColumnName("sinopse")
            .HasMaxLength(2000);

        builder.Property(l => l.QuantidadeTotal)
            .HasColumnName("quantidade_total")
            .IsRequired();

        builder.Property(l => l.QuantidadeDisponivel)
            .HasColumnName("quantidade_disponivel")
            .IsRequired();

        builder.Property(l => l.Ativo)
            .HasColumnName("ativo")
            .HasDefaultValue(true);

        builder.Property(l => l.CategoriaId)
            .HasColumnName("id_categoria")
            .IsRequired();

        builder.HasOne(l => l.Categoria)
            .WithMany(c => c.Livros)
            .HasForeignKey(l => l.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(l => l.Autores)
            .WithMany(a => a.Livros)
            .UsingEntity("livros_autores");
    }
}

