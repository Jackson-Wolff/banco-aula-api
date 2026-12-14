using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class TransacaoRepository : ITransacaoRepository
{
    private readonly BancoContext _context;
    public TransacaoRepository(BancoContext context) => _context = context;

    public async Task<List<Transacao>> ListarExtratoAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo)
    {
        var query = _context.Transacoes
            .AsNoTracking()
            .Where(t => t.ContaId == contaId);

        if (de.HasValue)
            query = query.Where(t => t.DataHora >= de.Value);

        if (ate.HasValue)
        {
            var fimDoDia = ate.Value.Date.AddDays(1).AddTicks(-1);
            query = query.Where(t => t.DataHora <= fimDoDia);
        }

        if (tipo.HasValue)
            query = query.Where(t => t.Tipo == tipo.Value);

        return await query
            .OrderByDescending(t => t.DataHora)
            .ThenByDescending(t => t.Id)
            .ToListAsync();
    }

    public void Adicionar(Transacao transacao) => _context.Transacoes.Add(transacao);

    public async Task SalvarAlteracoesAsync() => await _context.SaveChangesAsync();
}