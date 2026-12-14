using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;

namespace BancoAula.Api.Repositories;

public interface ITransacaoRepository
{
    Task<List<Transacao>> ListarExtratoAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo);
    void Adicionar(Transacao transacao);
    Task SalvarAlteracoesAsync();
}