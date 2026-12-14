using BancoAula.Api.Dtos;

namespace BancoAula.Api.Services;

public interface IClienteService
{
    Task<List<ClienteResponseDto>> ListarTodosAsync();
    Task<ClienteResponseDto> BuscarPorIdAsync(int id);
    Task<ClienteResponseDto> CriarAsync(CriarClienteDto dto);
    Task<ClienteResponseDto> AtualizarAsync(int id, AtualizarClienteDto dto);
    Task RemoverAsync(int id);
}