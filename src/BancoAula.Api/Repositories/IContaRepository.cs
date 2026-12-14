using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Repositories;

public interface IContaRepository
{
    Task<List<Conta>> ListarComFiltrosAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa);
    Task<Conta?> BuscarPorIdAsync(int id);
    Task<Conta?> BuscarPorIdComDetalhesAsync(int id);
    Task<Conta?> BuscarPorNumeroAsync(string numero);
    Task<bool> PossuiEmprestimoAbertoOuCartaoAtivoAsync(int contaId);
    Task AdicionarAsync(Conta conta);
    Task AtualizarAsync(Conta conta);
}