using BancoAula.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Data;

public class BancoContext : DbContext
{
    public BancoContext(DbContextOptions<BancoContext> options) : base(options) { }

    public DbSet<Agencia> Agencias => Set<Agencia>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();
    public DbSet<Emprestimo> Emprestimos => Set<Emprestimo>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();
    public DbSet<Cartao> Cartoes => Set<Cartao>();
    public DbSet<CompraCartao> ComprasCartao => Set<CompraCartao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Agencia
        modelBuilder.Entity<Agencia>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Nome).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Cidade).IsRequired().HasMaxLength(100);
        });

        // Cliente
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Nome).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Cpf).IsRequired().HasMaxLength(14);
            entity.HasIndex(c => c.Cpf).IsUnique(); // RF01 e RF03: CPF único
            entity.Property(c => c.Email).IsRequired().HasMaxLength(150);
            entity.Property(c => c.Cidade).IsRequired().HasMaxLength(100);
        });

        // Conta
        modelBuilder.Entity<Conta>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Numero).IsRequired().HasMaxLength(20);
            entity.HasIndex(c => c.Numero).IsUnique(); // RF01 e RF04: Número da conta único
            entity.Property(c => c.Tipo).HasConversion<string>().HasMaxLength(20); // Enum como texto
            entity.Property(c => c.Saldo).HasColumnType("decimal(12,2)"); // RNF01

            entity.HasOne(c => c.Cliente)
                  .WithMany(cl => cl.Contas)
                  .HasForeignKey(c => c.ClienteId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Agencia)
                  .WithMany(a => a.Contas)
                  .HasForeignKey(c => c.AgenciaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Transacao
        modelBuilder.Entity<Transacao>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Descricao).IsRequired().HasMaxLength(200);
            entity.Property(t => t.Tipo).HasConversion<string>().HasMaxLength(30); // Enum como texto
            entity.Property(t => t.Valor).HasColumnType("decimal(12,2)");

            entity.HasOne(t => t.Conta)
                  .WithMany(c => c.Transacoes)
                  .HasForeignKey(t => t.ContaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Emprestimo
        modelBuilder.Entity<Emprestimo>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ValorSolicitado).HasColumnType("decimal(12,2)");
            entity.Property(e => e.TaxaJurosMensal).HasColumnType("decimal(5,4)");
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20); // Enum como texto
            entity.Property(e => e.MotivoRecusa).HasMaxLength(250);

            entity.HasOne(e => e.Cliente)
                  .WithMany(cl => cl.Emprestimos)
                  .HasForeignKey(e => e.ClienteId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Conta)
                  .WithMany(c => c.Emprestimos)
                  .HasForeignKey(e => e.ContaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // Parcela
        modelBuilder.Entity<Parcela>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Valor).HasColumnType("decimal(12,2)");
            entity.Property(p => p.Status).HasConversion<string>().HasMaxLength(20); // Enum como texto

            entity.HasOne(p => p.Emprestimo)
                  .WithMany(e => e.Parcelas)
                  .HasForeignKey(p => p.EmprestimoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Cartao
        modelBuilder.Entity<Cartao>(entity =>
        {
            entity.HasKey(ca => ca.Id);
            entity.Property(ca => ca.Numero).IsRequired().HasMaxLength(16);
            entity.HasIndex(ca => ca.Numero).IsUnique();
            entity.Property(ca => ca.NomeImpresso).IsRequired().HasMaxLength(100);
            entity.Property(ca => ca.Limite).HasColumnType("decimal(12,2)");
            entity.Property(ca => ca.LimiteDisponivel).HasColumnType("decimal(12,2)");
            entity.Property(ca => ca.Status).HasConversion<string>().HasMaxLength(20); // Enum como texto

            entity.HasOne(ca => ca.Conta)
                  .WithMany(c => c.Cartoes)
                  .HasForeignKey(ca => ca.ContaId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // CompraCartao
        modelBuilder.Entity<CompraCartao>(entity =>
        {
            entity.HasKey(cc => cc.Id);
            entity.Property(cc => cc.Descricao).IsRequired().HasMaxLength(200);
            entity.Property(cc => cc.Valor).HasColumnType("decimal(12,2)");

            entity.HasOne(cc => cc.Cartao)
                  .WithMany(ca => ca.Compras)
                  .HasForeignKey(cc => cc.CartaoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}