using BancoAula.Api.Dtos;

namespace BancoAula.Api.Services;

public interface IAgenciaService
{
    Task<List<AgenciaResponseDto>> ListarTodasAsync();
    Task<AgenciaResponseDto> BuscarPorIdAsync(int id);
    Task<AgenciaResponseDto> CriarAsync(CriarAgenciaDto dto);
    Task<AgenciaResponseDto> AtualizarAsync(int id, AtualizarAgenciaDto dto);
    Task RemoverAsync(int id);
}