using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Repositories;

public interface IClienteRepository
{
    Task<List<Cliente>> ListarTodosAsync();
    Task<Cliente?> BuscarPorIdAsync(int id);
    Task<Cliente?> BuscarPorCpfAsync(string cpf);
    Task<bool> PossuiVinculosAsync(int id);
    Task AdicionarAsync(Cliente cliente);
    Task AtualizarAsync(Cliente cliente);
    Task RemoverAsync(Cliente cliente);
}