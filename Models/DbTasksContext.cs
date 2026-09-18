using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AT_SAEP2.Models;

public partial class DbTasksContext : DbContext
{
    public DbTasksContext(DbContextOptions<DbTasksContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Centraldecusto> Centraldecustos { get; set; }

    public virtual DbSet<Departamento> Departamentos { get; set; }

    public virtual DbSet<Funcionario> Funcionarios { get; set; }

    public virtual DbSet<Incidente> Incidentes { get; set; }

    public virtual DbSet<Tarefa> Tarefas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Centraldecusto>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("PRIMARY");

            entity.ToTable("centraldecusto");

            entity.Property(e => e.Codigo).HasColumnType("int(11)");
            entity.Property(e => e.NomeCentral).HasMaxLength(250);
            entity.Property(e => e.ValorMetaAnual)
                .HasPrecision(10)
                .HasDefaultValueSql("'0'");
        });

        modelBuilder.Entity<Departamento>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("PRIMARY");

            entity.ToTable("departamento");

            entity.Property(e => e.Codigo).HasColumnType("int(11)");
            entity.Property(e => e.Ativo).HasColumnType("bit(1)");
            entity.Property(e => e.Descricao).HasMaxLength(250);
        });

        modelBuilder.Entity<Funcionario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("funcionario");

            entity.Property(e => e.Id)
                .HasColumnType("int(11)")
                .HasColumnName("ID");
            entity.Property(e => e.Cargo).HasMaxLength(50);
            entity.Property(e => e.Nome).HasMaxLength(100);
        });

        modelBuilder.Entity<Incidente>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("PRIMARY");

            entity.ToTable("incidente");

            entity.Property(e => e.Codigo).HasColumnType("int(11)");
            entity.Property(e => e.DataIncidente).HasColumnType("datetime");
            entity.Property(e => e.DescricaoProblema).HasMaxLength(250);
            entity.Property(e => e.Resolvido).HasMaxLength(3);
            entity.Property(e => e.Solucao).HasMaxLength(250);
        });

        modelBuilder.Entity<Tarefa>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("PRIMARY");

            entity.ToTable("tarefa");

            entity.HasIndex(e => e.FuncionarioId, "FK_Tarefa_Funcionario");

            entity.Property(e => e.Codigo).HasColumnType("int(11)");
            entity.Property(e => e.DataCancelada).HasColumnType("datetime");
            entity.Property(e => e.DataFinalizada).HasColumnType("datetime");
            entity.Property(e => e.DataIniciada).HasColumnType("datetime");
            entity.Property(e => e.DataPlanejada).HasColumnType("datetime");
            entity.Property(e => e.Descricao).HasMaxLength(200);
            entity.Property(e => e.FuncionarioId).HasColumnType("int(11)");
            entity.Property(e => e.Prazo).HasMaxLength(20);
            entity.Property(e => e.StatusTarefa).HasMaxLength(30);

            entity.HasOne(d => d.Funcionario).WithMany(p => p.Tarefas)
                .HasForeignKey(d => d.FuncionarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Tarefa_Funcionario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
