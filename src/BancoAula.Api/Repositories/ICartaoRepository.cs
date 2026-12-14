using BancoAula.Api.Models.Entities;

namespace BancoAula.Api.Repositories;

public interface ICartaoRepository
{
    Task<List<Cartao>> ListarPorContaAsync(int? contaId);
    Task<Cartao?> BuscarPorIdAsync(int id);
    Task<Cartao?> BuscarPorIdComComprasAsync(int id);
    Task<bool> NumeroExisteAsync(string numero);
    void Adicionar(Cartao cartao);
    void AdicionarCompra(CompraCartao compra);
    Task SalvarAlteracoesAsync();
}