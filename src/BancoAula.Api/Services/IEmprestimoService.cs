using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Services;

public interface IEmprestimoService
{
    Task<EmprestimoDetalhadoResponseDto> SolicitarEmprestimoAsync(SolicitarEmprestimoDto dto);
    Task<List<EmprestimoResumoResponseDto>> ListarEmprestimosAsync(int? clienteId, StatusEmprestimo? status);
    Task<EmprestimoDetalhadoResponseDto> BuscarPorIdAsync(int id);
    Task<ParcelaResponseDto> PagarParcelaAsync(int emprestimoId, int numeroParcela);
}