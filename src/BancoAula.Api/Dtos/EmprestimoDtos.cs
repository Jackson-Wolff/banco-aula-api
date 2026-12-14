using System.ComponentModel.DataAnnotations;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

public record SolicitarEmprestimoDto(
    [Required] int ClienteId,
    [Required] int ContaId,
    [Required] decimal ValorSolicitado,
    [Required] int QuantidadeParcelas
);

public record ParcelaResponseDto(
    int Id,
    int Numero,
    decimal Valor,
    DateTime DataVencimento,
    StatusParcela Status,
    DateTime? DataPagamento
);

public record EmprestimoResumoResponseDto(
    int Id,
    int ClienteId,
    int ContaId,
    decimal ValorSolicitado,
    decimal TaxaJurosMensal,
    int QuantidadeParcelas,
    StatusEmprestimo Status,
    string? MotivoRecusa,
    DateTime DataSolicitacao
);

public record EmprestimoDetalhadoResponseDto(
    int Id,
    int ClienteId,
    int ContaId,
    decimal ValorSolicitado,
    decimal TaxaJurosMensal,
    int QuantidadeParcelas,
    StatusEmprestimo Status,
    string? MotivoRecusa,
    DateTime DataSolicitacao,
    decimal ValorTotalAPagar,
    List<ParcelaResponseDto> Parcelas
);