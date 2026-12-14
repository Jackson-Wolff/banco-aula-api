using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Services;

public interface IOperacaoBancariaService
{
    Task<TransacaoResponseDto> DepositarAsync(int contaId, MovimentacaoDto dto);
    Task<TransacaoResponseDto> SacarAsync(int contaId, MovimentacaoDto dto);
    Task TransferirAsync(TransferenciaDto dto);
    Task<ExtratoResponseDto> ConsultarExtratoAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo);
}