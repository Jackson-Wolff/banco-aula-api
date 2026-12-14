using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Repositories;

namespace BancoAula.Api.Services;

public class AgenciaService : IAgenciaService
{
    private readonly IAgenciaRepository _repository;
    public AgenciaService(IAgenciaRepository repository) => _repository = repository;

    public async Task<List<AgenciaResponseDto>> ListarTodasAsync()
    {
        var agencias = await _repository.ListarTodasAsync();
        return agencias.Select(a => new AgenciaResponseDto(a.Id, a.Nome, a.Cidade)).ToList();
    }

    public async Task<AgenciaResponseDto> BuscarPorIdAsync(int id)
    {
        var agencia = await _repository.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Agência com Id {id} não encontrada.");
        return new AgenciaResponseDto(agencia.Id, agencia.Nome, agencia.Cidade);
    }

    public async Task<AgenciaResponseDto> CriarAsync(CriarAgenciaDto dto)
    {
        var agencia = new Agencia { Nome = dto.Nome.Trim(), Cidade = dto.Cidade.Trim() };
        await _repository.AdicionarAsync(agencia);
        return new AgenciaResponseDto(agencia.Id, agencia.Nome, agencia.Cidade);
    }

    public async Task<AgenciaResponseDto> AtualizarAsync(int id, AtualizarAgenciaDto dto)
    {
        var agencia = await _repository.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Agência com Id {id} não encontrada.");

        agencia.Nome = dto.Nome.Trim();
        agencia.Cidade = dto.Cidade.Trim();
        await _repository.AtualizarAsync(agencia);

        return new AgenciaResponseDto(agencia.Id, agencia.Nome, agencia.Cidade);
    }

    public async Task RemoverAsync(int id)
    {
        var agencia = await _repository.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Agência com Id {id} não encontrada.");

        if (await _repository.PossuiContasVinculadasAsync(id))
            throw new ConflitoException("Não é possível remover uma agência que possui contas vinculadas.");

        await _repository.RemoverAsync(agencia);
    }
}