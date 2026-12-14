using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Repositories;

public interface IAgenciaRepository
{
    Task<List<Agencia>> ListarTodasAsync();
    Task<Agencia?> BuscarPorIdAsync(int id);
    Task<bool> PossuiContasVinculadasAsync(int id);
    Task AdicionarAsync(Agencia agencia);
    Task AtualizarAsync(Agencia agencia);
    Task RemoverAsync(Agencia agencia);
}