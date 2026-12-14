using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories;

namespace BancoAula.Api.Services;

public class ContaService : IContaService
{
    private readonly IContaRepository _contaRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IAgenciaRepository _agenciaRepository;

    public ContaService(
        IContaRepository contaRepository,
        IClienteRepository clienteRepository,
        IAgenciaRepository agenciaRepository)
    {
        _contaRepository = contaRepository;
        _clienteRepository = clienteRepository;
        _agenciaRepository = agenciaRepository;
    }

    public async Task<ContaResponseDto> AbrirContaAsync(AbrirContaDto dto)
    {
        if (await _clienteRepository.BuscarPorIdAsync(dto.ClienteId) == null)
            throw new NaoEncontradoException($"Cliente com Id {dto.ClienteId} não encontrado.");

        if (await _agenciaRepository.BuscarPorIdAsync(dto.AgenciaId) == null)
            throw new NaoEncontradoException($"Agência com Id {dto.AgenciaId} não encontrada.");

        var numeroLimpo = dto.Numero.Trim();
        if (await _contaRepository.BuscarPorNumeroAsync(numeroLimpo) != null)
            throw new ConflitoException($"Já existe uma conta cadastrada com o número {numeroLimpo}.");

        var conta = new Conta
        {
            ClienteId = dto.ClienteId,
            AgenciaId = dto.AgenciaId,
            Numero = numeroLimpo,
            Tipo = dto.Tipo,
            Saldo = 0m,
            Ativa = true
        };

        await _contaRepository.AdicionarAsync(conta);
        return new ContaResponseDto(conta.Id, conta.ClienteId, conta.AgenciaId, conta.Numero, conta.Tipo, conta.Saldo, conta.Ativa);
    }

    public async Task<List<ContaResponseDto>> ListarContasAsync(int? clienteId, int? agenciaId, TipoConta? tipo, bool? ativa)
    {
        var contas = await _contaRepository.ListarComFiltrosAsync(clienteId, agenciaId, tipo, ativa);
        return contas.Select(c => new ContaResponseDto(c.Id, c.ClienteId, c.AgenciaId, c.Numero, c.Tipo, c.Saldo, c.Ativa)).ToList();
    }

    public async Task<ContaDetalhadaResponseDto> BuscarPorIdAsync(int id)
    {
        var conta = await _contaRepository.BuscarPorIdComDetalhesAsync(id)
            ?? throw new NaoEncontradoException($"Conta com Id {id} não encontrada.");

        return new ContaDetalhadaResponseDto(
            conta.Id,
            conta.Numero,
            conta.Tipo,
            conta.Saldo,
            conta.Ativa,
            new ClienteResponseDto(conta.Cliente.Id, conta.Cliente.Nome, conta.Cliente.Cpf, conta.Cliente.Email, conta.Cliente.Cidade),
            new AgenciaResponseDto(conta.Agencia.Id, conta.Agencia.Nome, conta.Agencia.Cidade)
        );
    }

    public async Task<ContaResponseDto> EncerrarContaAsync(int id)
    {
        var conta = await _contaRepository.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Conta com Id {id} não encontrada.");

        if (!conta.Ativa)
            throw new NegocioException("A conta já se encontra encerrada.");

        if (conta.Saldo != 0m)
            throw new NegocioException("Só é permitido encerrar contas com saldo igual a zero.");

        if (await _contaRepository.PossuiEmprestimoAbertoOuCartaoAtivoAsync(id))
            throw new NegocioException("Não é possível encerrar a conta pois há empréstimo aprovado em aberto ou cartão ativo vinculado.");

        conta.Ativa = false;
        await _contaRepository.AtualizarAsync(conta);

        return new ContaResponseDto(conta.Id, conta.ClienteId, conta.AgenciaId, conta.Numero, conta.Tipo, conta.Saldo, conta.Ativa);
    }
}