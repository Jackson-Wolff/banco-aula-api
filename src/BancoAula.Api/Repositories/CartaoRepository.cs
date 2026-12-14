using BancoAula.Api.Data;
using BancoAula.Api.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BancoAula.Api.Repositories;

public class CartaoRepository : ICartaoRepository
{
    private readonly BancoContext _context;
    public CartaoRepository(BancoContext context) => _context = context;

    public async Task<List<Cartao>> ListarPorContaAsync(int? contaId)
    {
        var query = _context.Cartoes.AsNoTracking().AsQueryable();

        if (contaId.HasValue)
            query = query.Where(c => c.ContaId == contaId.Value);

        return await query.OrderByDescending(c => c.Id).ToListAsync();
    }

    public async Task<Cartao?> BuscarPorIdAsync(int id) =>
        await _context.Cartoes
            .Include(c => c.Conta)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Cartao?> BuscarPorIdComComprasAsync(int id) =>
        await _context.Cartoes
            .Include(c => c.Conta)
            .Include(c => c.Compras)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<bool> NumeroExisteAsync(string numero) =>
        await _context.Cartoes.AnyAsync(c => c.Numero == numero);

    public void Adicionar(Cartao cartao) => _context.Cartoes.Add(cartao);

    public void AdicionarCompra(CompraCartao compra) => _context.ComprasCartao.Add(compra);

    public async Task SalvarAlteracoesAsync() => await _context.SaveChangesAsync();
}