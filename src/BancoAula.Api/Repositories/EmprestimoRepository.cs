using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class EmprestimoRepository : IEmprestimoRepository
{
    private readonly BancoContext _context;
    public EmprestimoRepository(BancoContext context) => _context = context;

    public async Task<List<Emprestimo>> ListarComFiltrosAsync(int? clienteId, StatusEmprestimo? status)
    {
        var query = _context.Emprestimos.AsNoTracking().AsQueryable();

        if (clienteId.HasValue)
            query = query.Where(e => e.ClienteId == clienteId.Value);

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        return await query
            .OrderByDescending(e => e.DataSolicitacao)
            .ToListAsync();
    }

    public async Task<Emprestimo?> BuscarPorIdComParcelasAsync(int id) =>
        await _context.Emprestimos
            .Include(e => e.Parcelas.OrderBy(p => p.Numero))
            .Include(e => e.Conta)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task<decimal> ObterSaldoTotalContasAtivasClienteAsync(int clienteId) =>
        await _context.Contas
            .Where(c => c.ClienteId == clienteId && c.Ativa)
            .SumAsync(c => c.Saldo);

    public void Adicionar(Emprestimo emprestimo) => _context.Emprestimos.Add(emprestimo);

    public async Task SalvarAlteracoesAsync() => await _context.SaveChangesAsync();
}