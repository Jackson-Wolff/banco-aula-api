using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Models.Entities;

public class Emprestimo
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public int ContaId { get; set; }
    public decimal ValorSolicitado { get; set; }
    public decimal TaxaJurosMensal { get; set; } = 0.02m;
    public int QuantidadeParcelas { get; set; }
    public StatusEmprestimo Status { get; set; }
    public string? MotivoRecusa { get; set; }
    public DateTime DataSolicitacao { get; set; } = DateTime.UtcNow;

    public Cliente Cliente { get; set; } = null!;
    public Conta Conta { get; set; } = null!;
    public ICollection<Parcela> Parcelas { get; set; } = new List<Parcela>();
}