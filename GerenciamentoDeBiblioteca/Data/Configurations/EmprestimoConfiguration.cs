using GerenciamentoDeBiblioteca.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GerenciamentoDeBiblioteca.Data.Configurations;

/// <summary>
/// Configuração Fluent API da tabela de empréstimos.
/// </summary>
public class EmprestimoConfiguration : IEntityTypeConfiguration<Emprestimo>
{
    public void Configure(EntityTypeBuilder<Emprestimo> builder)
    {
        builder.ToTable("emprestimos");

        builder.HasKey(e => e.EmprestimoId);

        builder.Property(e => e.EmprestimoId)
            .HasColumnName("id_emprestimo");

        builder.Property(e => e.LivroId)
            .HasColumnName("id_livro")
            .IsRequired();

        builder.Property(e => e.UsuarioId)
            .HasColumnName("id_usuario")
            .IsRequired();

        builder.Property(e => e.DataEmprestimo)
            .HasColumnName("data_emprestimo")
            .IsRequired();

        builder.Property(e => e.DataPrevistaDevolucao)
            .HasColumnName("data_prevista_devolucao")
            .IsRequired();

        builder.Property(e => e.DataDevolucao)
            .HasColumnName("data_devolucao");

        builder.HasOne(e => e.Livro)
            .WithMany(l => l.Emprestimos)
            .HasForeignKey(e => e.LivroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Usuario)
            .WithMany(u => u.Emprestimos)
            .HasForeignKey(e => e.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

