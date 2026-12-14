using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class AgenciaRepository : IAgenciaRepository
{
    private readonly BancoContext _context;
    public AgenciaRepository(BancoContext context) => _context = context;

    public async Task<List<Agencia>> ListarTodasAsync() =>
        await _context.Agencias.AsNoTracking().ToListAsync();

    public async Task<Agencia?> BuscarPorIdAsync(int id) =>
        await _context.Agencias.FindAsync(id);

    public async Task<bool> PossuiContasVinculadasAsync(int id) =>
        await _context.Contas.AnyAsync(c => c.AgenciaId == id);

    public async Task AdicionarAsync(Agencia agencia)
    {
        _context.Agencias.Add(agencia);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Agencia agencia)
    {
        _context.Agencias.Update(agencia);
        await _context.SaveChangesAsync();
    }

    public async Task RemoverAsync(Agencia agencia)
    {
        _context.Agencias.Remove(agencia);
        await _context.SaveChangesAsync();
    }
}