using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Services;

public interface IContaService
{
    Task<ContaResponseDto> AbrirContaAsync(AbrirContaDto dto);
    Task<List<ContaResponseDto>> ListarContasAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa);
    Task<ContaDetalhadaResponseDto> BuscarPorIdAsync(int id);
    Task<ContaResponseDto> EncerrarContaAsync(int id);
}