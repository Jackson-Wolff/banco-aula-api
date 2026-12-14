using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories;

namespace BancoAula.Api.Services;

public class OperacaoBancariaService : IOperacaoBancariaService
{
    private readonly IContaRepository _contaRepository;
    private readonly ITransacaoRepository _transacaoRepository;

    public OperacaoBancariaService(IContaRepository contaRepository, ITransacaoRepository transacaoRepository)
    {
        _contaRepository = contaRepository;
        _transacaoRepository = transacaoRepository;
    }

    public async Task<TransacaoResponseDto> DepositarAsync(int contaId, MovimentacaoDto dto)
    {
        if (dto.Valor <= 0)
            throw new NegocioException("O valor do depósito deve ser maior que zero.");

        var conta = await _contaRepository.BuscarPorIdAsync(contaId)
            ?? throw new NaoEncontradoException($"Conta com Id {contaId} não encontrada.");

        if (!conta.Ativa)
            throw new NegocioException("Não é possível realizar depósito em uma conta inativa.");

        conta.Saldo += dto.Valor;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? "Depósito em conta" : dto.Descricao.Trim(),
            Tipo = TipoTransacao.Deposito,
            Valor = dto.Valor,
            DataHora = DateTime.UtcNow
        };

        _transacaoRepository.Adicionar(transacao);
        await _transacaoRepository.SalvarAlteracoesAsync();

        return new TransacaoResponseDto(transacao.Id, transacao.ContaId, transacao.Descricao, transacao.Tipo, transacao.Valor, transacao.DataHora);
    }

    public async Task<TransacaoResponseDto> SacarAsync(int contaId, MovimentacaoDto dto)
    {
        if (dto.Valor <= 0)
            throw new NegocioException("O valor do saque deve ser maior que zero.");

        var conta = await _contaRepository.BuscarPorIdAsync(contaId)
            ?? throw new NaoEncontradoException($"Conta com Id {contaId} não encontrada.");

        if (!conta.Ativa)
            throw new NegocioException("Não é possível realizar saque em uma conta inativa.");

        if (conta.Saldo < dto.Valor)
            throw new NegocioException("Saldo insuficiente.");

        conta.Saldo -= dto.Valor;

        var transacao = new Transacao
        {
            ContaId = conta.Id,
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? "Saque em conta" : dto.Descricao.Trim(),
            Tipo = TipoTransacao.Saque,
            Valor = dto.Valor,
            DataHora = DateTime.UtcNow
        };

        _transacaoRepository.Adicionar(transacao);
        await _transacaoRepository.SalvarAlteracoesAsync();

        return new TransacaoResponseDto(transacao.Id, transacao.ContaId, transacao.Descricao, transacao.Tipo, transacao.Valor, transacao.DataHora);
    }

    public async Task TransferirAsync(TransferenciaDto dto)
    {
        if (dto.Valor <= 0)
            throw new NegocioException("O valor da transferência deve ser maior que zero.");

        if (dto.ContaOrigemId == dto.ContaDestinoId)
            throw new NegocioException("A conta de origem e a conta de destino devem ser diferentes.");

        var origem = await _contaRepository.BuscarPorIdAsync(dto.ContaOrigemId)
            ?? throw new NaoEncontradoException($"Conta de origem com Id {dto.ContaOrigemId} não encontrada.");

        var destino = await _contaRepository.BuscarPorIdAsync(dto.ContaDestinoId)
            ?? throw new NaoEncontradoException($"Conta de destino com Id {dto.ContaDestinoId} não encontrada.");

        if (!origem.Ativa || !destino.Ativa)
            throw new NegocioException("Ambas as contas devem estar ativas para realizar a transferência.");

        if (origem.Saldo < dto.Valor)
            throw new NegocioException("Saldo insuficiente.");

        origem.Saldo -= dto.Valor;
        destino.Saldo += dto.Valor;

        var agora = DateTime.UtcNow;
        var descBase = string.IsNullOrWhiteSpace(dto.Descricao) ? string.Empty : $" - {dto.Descricao.Trim()}";

        _transacaoRepository.Adicionar(new Transacao
        {
            ContaId = origem.Id,
            Descricao = $"Transferência enviada para conta {destino.Numero}{descBase}",
            Tipo = TipoTransacao.TransferenciaEnviada,
            Valor = dto.Valor,
            DataHora = agora
        });

        _transacaoRepository.Adicionar(new Transacao
        {
            ContaId = destino.Id,
            Descricao = $"Transferência recebida da conta {origem.Numero}{descBase}",
            Tipo = TipoTransacao.TransferenciaRecebida,
            Valor = dto.Valor,
            DataHora = agora
        });

        // Operação atômica: único SaveChangesAsync salva os 2 saldos e as 2 transações juntos
        await _transacaoRepository.SalvarAlteracoesAsync();
    }

    public async Task<ExtratoResponseDto> ConsultarExtratoAsync(int contaId, DateTime? de, DateTime? ate, TipoTransacao? tipo)
    {
        var conta = await _contaRepository.BuscarPorIdAsync(contaId)
            ?? throw new NaoEncontradoException($"Conta com Id {contaId} não encontrada.");

        var transacoes = await _transacaoRepository.ListarExtratoAsync(contaId, de, ate, tipo);
        var listaDto = transacoes
            .Select(t => new TransacaoResponseDto(t.Id, t.ContaId, t.Descricao, t.Tipo, t.Valor, t.DataHora))
            .ToList();

        return new ExtratoResponseDto(conta.Id, conta.Numero, conta.Saldo, listaDto);
    }
}