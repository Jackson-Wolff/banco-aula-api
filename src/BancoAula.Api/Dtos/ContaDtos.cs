using System.ComponentModel.DataAnnotations;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Dtos;

public record AbrirContaDto(
    [Required] int ClienteId,
    [Required] int AgenciaId,
    [Required(ErrorMessage = "Número da conta é obrigatório.")] string Numero,
    [Required] TipoConta Tipo
);

public record ContaResponseDto(
    int Id,
    int ClienteId,
    int AgenciaId,
    string Numero,
    TipoConta Tipo,
    decimal Saldo,
    bool Ativa
);

public record ContaDetalhadaResponseDto(
    int Id,
    string Numero,
    TipoConta Tipo,
    decimal Saldo,
    bool Ativa,
    ClienteResponseDto Cliente,
    AgenciaResponseDto Agencia
);