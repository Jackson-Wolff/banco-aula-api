using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Repositories;

namespace BancoAula.Api.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _repository;
    public ClienteService(IClienteRepository repository) => _repository = repository;

    public async Task<List<ClienteResponseDto>> ListarTodosAsync()
    {
        var clientes = await _repository.ListarTodosAsync();
        return clientes.Select(c => new ClienteResponseDto(c.Id, c.Nome, c.Cpf, c.Email, c.Cidade)).ToList();
    }

    public async Task<ClienteResponseDto> BuscarPorIdAsync(int id)
    {
        var cliente = await _repository.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Cliente com Id {id} não encontrado.");
        return new ClienteResponseDto(cliente.Id, cliente.Nome, cliente.Cpf, cliente.Email, cliente.Cidade);
    }

    public async Task<ClienteResponseDto> CriarAsync(CriarClienteDto dto)
    {
        var cpfLimpo = dto.Cpf.Trim();
        if (await _repository.BuscarPorCpfAsync(cpfLimpo) != null)
            throw new ConflitoException($"Já existe um cliente cadastrado com o CPF {cpfLimpo}.");

        var cliente = new Cliente
        {
            Nome = dto.Nome.Trim(),
            Cpf = cpfLimpo,
            Email = dto.Email.Trim(),
            Cidade = dto.Cidade.Trim()
        };

        await _repository.AdicionarAsync(cliente);
        return new ClienteResponseDto(cliente.Id, cliente.Nome, cliente.Cpf, cliente.Email, cliente.Cidade);
    }

    public async Task<ClienteResponseDto> AtualizarAsync(int id, AtualizarClienteDto dto)
    {
        var cliente = await _repository.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Cliente com Id {id} não encontrado.");

        cliente.Nome = dto.Nome.Trim();
        cliente.Email = dto.Email.Trim();
        cliente.Cidade = dto.Cidade.Trim();
        await _repository.AtualizarAsync(cliente);

        return new ClienteResponseDto(cliente.Id, cliente.Nome, cliente.Cpf, cliente.Email, cliente.Cidade);
    }

    public async Task RemoverAsync(int id)
    {
        var cliente = await _repository.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Cliente com Id {id} não encontrado.");

        if (await _repository.PossuiVinculosAsync(id))
            throw new ConflitoException("Não é possível remover um cliente que possui contas ou empréstimos vinculados.");

        await _repository.RemoverAsync(cliente);
    }
}