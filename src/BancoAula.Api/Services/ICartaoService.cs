using BancoAula.Api.Dtos;

namespace BancoAula.Api.Services;

public interface ICartaoService
{
    Task<CartaoResponseDto> EmitirCartaoAsync(SolicitarCartaoDto dto);
    Task<List<CartaoResponseDto>> ListarCartoesAsync(int? contaId);
    Task<CartaoResponseDto> BuscarPorIdAsync(int id);
    Task<FaturaResponseDto> RegistrarCompraAsync(int cartaoId, CompraCartaoDto dto);
    Task<FaturaResponseDto> ConsultarFaturaAsync(int cartaoId);
    Task<CartaoResponseDto> PagarFaturaAsync(int cartaoId, PagarFaturaDto? dto);
    Task<CartaoResponseDto> AlterarBloqueioAsync(int cartaoId, bool bloquear);
}