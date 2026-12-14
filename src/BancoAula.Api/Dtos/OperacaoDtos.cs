using System.ComponentModel.DataAnnotations;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

public record MovimentacaoDto(
    [Required][Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")] decimal Valor,
    string? Descricao
);

public record TransferenciaDto(
    [Required] int ContaOrigemId,
    [Required] int ContaDestinoId,
    [Required][Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")] decimal Valor,
    string? Descricao
);

public record TransacaoResponseDto(
    int Id,
    int ContaId,
    string Descricao,
    TipoTransacao Tipo,
    decimal Valor,
    DateTime DataHora
);

public record ExtratoResponseDto(
    int ContaId,
    string NumeroConta,
    decimal SaldoAtual,
    List<TransacaoResponseDto> Transacoes
);