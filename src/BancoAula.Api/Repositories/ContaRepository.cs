using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class ContaRepository : IContaRepository
{
    private readonly BancoContext _context;
    public ContaRepository(BancoContext context) => _context = context;

    public async Task<List<Conta>> ListarComFiltrosAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        var query = _context.Contas.AsNoTracking().AsQueryable();

        if (clienteId.HasValue) query = query.Where(c => c.ClienteId == clienteId.Value);
        if (agenciaId.HasValue) query = query.Where(c => c.AgenciaId == agenciaId.Value);
        if (tipo.HasValue) query = query.Where(c => c.Tipo == tipo.Value);
        if (ativa.HasValue) query = query.Where(c => c.Ativa == ativa.Value);

        return await query.ToListAsync();
    }

    public async Task<Conta?> BuscarPorIdAsync(int id) =>
        await _context.Contas.FindAsync(id);

    public async Task<Conta?> BuscarPorIdComDetalhesAsync(int id) =>
        await _context.Contas
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Agencia)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Conta?> BuscarPorNumeroAsync(string numero) =>
        await _context.Contas.AsNoTracking().FirstOrDefaultAsync(c => c.Numero == numero);

    public async Task<bool> PossuiEmprestimoAbertoOuCartaoAtivoAsync(int contaId) =>
        await _context.Emprestimos.AnyAsync(e => e.ContaId == contaId && e.Status == StatusEmprestimo.Aprovado) ||
        await _context.Cartoes.AnyAsync(ca => ca.ContaId == contaId && ca.Status == StatusCartao.Ativo);

    public async Task AdicionarAsync(Conta conta)
    {
        _context.Contas.Add(conta);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Conta conta)
    {
        _context.Contas.Update(conta);
        await _context.SaveChangesAsync();
    }
}