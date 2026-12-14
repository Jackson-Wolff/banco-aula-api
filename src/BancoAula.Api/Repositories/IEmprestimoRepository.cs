using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Repositories;

public interface IEmprestimoRepository
{
    Task<List<Emprestimo>> ListarComFiltrosAsync(int? clienteId, StatusEmprestimo? status);
    Task<Emprestimo?> BuscarPorIdComParcelasAsync(int id);
    Task<decimal> ObterSaldoTotalContasAtivasClienteAsync(int clienteId);
    void Adicionar(Emprestimo emprestimo);
    Task SalvarAlteracoesAsync();
}