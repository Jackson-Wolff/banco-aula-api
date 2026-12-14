using System.ComponentModel.DataAnnotations;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

public record SolicitarCartaoDto(
    [Required] int ContaId,
    [Required][MaxLength(100)] string NomeImpresso,
    [Required][Range(100, 100000, ErrorMessage = "O limite solicitado deve estar entre R$ 100,00 e R$ 100.000,00.")] decimal Limite
);

public record CompraCartaoDto(
    [Required][Range(0.01, double.MaxValue, ErrorMessage = "O valor da compra deve ser maior que zero.")] decimal Valor,
    [Required][MaxLength(150)] string Descricao,
    [Range(1, 12, ErrorMessage = "O parcelamento deve ser entre 1 e 12 vezes.")] int Parcelas = 1
);

public record PagarFaturaDto(
    decimal? ValorPago
);

public record CartaoResponseDto(
    int Id,
    int ContaId,
    string NumeroMascarado,
    string NomeImpresso,
    decimal Limite,
    decimal LimiteDisponivel,
    StatusCartao Status,
    DateTime DataEmissao
);

public record CompraCartaoResponseDto(
    int Id,
    string Descricao,
    decimal Valor,
    DateTime DataCompra,
    bool Paga
);

public record FaturaResponseDto(
    int CartaoId,
    string NumeroMascarado,
    decimal ValorTotalFatura,
    decimal Limite,
    decimal LimiteDisponivel,
    List<CompraCartaoResponseDto> ComprasPendentes
);