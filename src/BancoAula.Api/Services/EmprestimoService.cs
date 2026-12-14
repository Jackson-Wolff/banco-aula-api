using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories;

namespace BancoAula.Api.Services;

public class EmprestimoService : IEmprestimoService
{
    private const decimal TaxaJurosMensalPadrao = 0.02m;

    private readonly IEmprestimoRepository _emprestimoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly IContaRepository _contaRepository;
    private readonly ITransacaoRepository _transacaoRepository;

    public EmprestimoService(
        IEmprestimoRepository emprestimoRepository,
        IClienteRepository clienteRepository,
        IContaRepository contaRepository,
        ITransacaoRepository transacaoRepository)
    {
        _emprestimoRepository = emprestimoRepository;
        _clienteRepository = clienteRepository;
        _contaRepository = contaRepository;
        _transacaoRepository = transacaoRepository;
    }

    public async Task<EmprestimoDetalhadoResponseDto> SolicitarEmprestimoAsync(SolicitarEmprestimoDto dto)
    {
        if (dto.ValorSolicitado < 500m || dto.ValorSolicitado > 50000m)
            throw new ArgumentException("O valor solicitado deve estar entre R$ 500,00 e R$ 50.000,00.");

        if (dto.QuantidadeParcelas < 6 || dto.QuantidadeParcelas > 48)
            throw new ArgumentException("A quantidade de parcelas deve estar entre 6 e 48.");

        if (await _clienteRepository.BuscarPorIdAsync(dto.ClienteId) == null)
            throw new NaoEncontradoException($"Cliente com Id {dto.ClienteId} não encontrado.");

        var conta = await _contaRepository.BuscarPorIdAsync(dto.ContaId)
            ?? throw new NaoEncontradoException($"Conta com Id {dto.ContaId} não encontrada.");

        if (conta.ClienteId != dto.ClienteId || !conta.Ativa)
            throw new NegocioException("A conta informada deve pertencer ao cliente e estar ativa.");

        var saldoTotalCliente = await _emprestimoRepository.ObterSaldoTotalContasAtivasClienteAsync(dto.ClienteId);
        var minimoExigido = dto.ValorSolicitado * 0.10m;
        var agora = DateTime.UtcNow;

        var emprestimo = new Emprestimo
        {
            ClienteId = dto.ClienteId,
            ContaId = dto.ContaId,
            ValorSolicitado = dto.ValorSolicitado,
            TaxaJurosMensal = TaxaJurosMensalPadrao,
            QuantidadeParcelas = dto.QuantidadeParcelas,
            DataSolicitacao = agora
        };

        if (saldoTotalCliente < minimoExigido)
        {
            emprestimo.Status = StatusEmprestimo.Recusado;
            emprestimo.MotivoRecusa = $"Saldo total nas contas ativas (R$ {saldoTotalCliente:F2}) inferior ao mínimo exigido de 10% do valor solicitado (R$ {minimoExigido:F2}).";
        }
        else
        {
            emprestimo.Status = StatusEmprestimo.Aprovado;

            // Tabela Price: Parcela = V * i / (1 - (1 + i)^-n)
            double v = (double)dto.ValorSolicitado;
            double i = (double)TaxaJurosMensalPadrao;
            int n = dto.QuantidadeParcelas;
            decimal valorParcela = Math.Round((decimal)(v * i / (1 - Math.Pow(1 + i, -n))), 2);

            for (int num = 1; num <= n; num++)
            {
                emprestimo.Parcelas.Add(new Parcela
                {
                    Numero = num,
                    Valor = valorParcela,
                    DataVencimento = agora.AddMonths(num),
                    Status = StatusParcela.Pendente
                });
            }

            // Credita o valor aprovado na conta e registra a transação
            conta.Saldo += dto.ValorSolicitado;

            _transacaoRepository.Adicionar(new Transacao
            {
                ContaId = conta.Id,
                Descricao = "Crédito de empréstimo aprovado",
                Tipo = TipoTransacao.Emprestimo,
                Valor = dto.ValorSolicitado,
                DataHora = agora
            });
        }

        _emprestimoRepository.Adicionar(emprestimo);
        await _emprestimoRepository.SalvarAlteracoesAsync();

        return MapearDetalhado(emprestimo);
    }

    public async Task<List<EmprestimoResumoResponseDto>> ListarEmprestimosAsync(int? clienteId, StatusEmprestimo? status)
    {
        var lista = await _emprestimoRepository.ListarComFiltrosAsync(clienteId, status);
        return lista.Select(e => new EmprestimoResumoResponseDto(
            e.Id, e.ClienteId, e.ContaId, e.ValorSolicitado, e.TaxaJurosMensal,
            e.QuantidadeParcelas, e.Status, e.MotivoRecusa, e.DataSolicitacao
        )).ToList();
    }

    public async Task<EmprestimoDetalhadoResponseDto> BuscarPorIdAsync(int id)
    {
        var emprestimo = await _emprestimoRepository.BuscarPorIdComParcelasAsync(id)
            ?? throw new NaoEncontradoException($"Empréstimo com Id {id} não encontrado.");

        return MapearDetalhado(emprestimo);
    }

    public async Task<ParcelaResponseDto> PagarParcelaAsync(int emprestimoId, int numeroParcela)
    {
        var emprestimo = await _emprestimoRepository.BuscarPorIdComParcelasAsync(emprestimoId)
            ?? throw new NaoEncontradoException($"Empréstimo com Id {emprestimoId} não encontrado.");

        if (emprestimo.Status == StatusEmprestimo.Recusado)
            throw new NegocioException("Não é possível pagar parcelas de um empréstimo recusado.");

        var parcela = emprestimo.Parcelas.FirstOrDefault(p => p.Numero == numeroParcela)
            ?? throw new NaoEncontradoException($"Parcela número {numeroParcela} não encontrada para este empréstimo.");

        if (parcela.Status == StatusParcela.Paga)
            throw new NegocioException("Esta parcela já foi paga.");

        if (emprestimo.Parcelas.Any(p => p.Numero < numeroParcela && p.Status == StatusParcela.Pendente))
            throw new NegocioException("As parcelas devem ser pagas em ordem. Há parcela anterior pendente.");

        if (!emprestimo.Conta.Ativa)
            throw new NegocioException("A conta vinculada ao empréstimo está inativa.");

        if (emprestimo.Conta.Saldo < parcela.Valor)
            throw new NegocioException("Saldo insuficiente.");

        var agora = DateTime.UtcNow;
        emprestimo.Conta.Saldo -= parcela.Valor;
        parcela.Status = StatusParcela.Paga;
        parcela.DataPagamento = agora;

        _transacaoRepository.Adicionar(new Transacao
        {
            ContaId = emprestimo.ContaId,
            Descricao = $"Pagamento da parcela {parcela.Numero}/{emprestimo.QuantidadeParcelas} do empréstimo #{emprestimo.Id}",
            Tipo = TipoTransacao.PagamentoParcela,
            Valor = parcela.Valor,
            DataHora = agora
        });

        if (emprestimo.Parcelas.All(p => p.Status == StatusParcela.Paga))
            emprestimo.Status = StatusEmprestimo.Quitado;

        await _emprestimoRepository.SalvarAlteracoesAsync();

        return new ParcelaResponseDto(parcela.Id, parcela.Numero, parcela.Valor, parcela.DataVencimento, parcela.Status, parcela.DataPagamento);
    }

    private static EmprestimoDetalhadoResponseDto MapearDetalhado(Emprestimo e)
    {
        var parcelasDto = e.Parcelas
            .OrderBy(p => p.Numero)
            .Select(p => new ParcelaResponseDto(p.Id, p.Numero, p.Valor, p.DataVencimento, p.Status, p.DataPagamento))
            .ToList();

        var totalAPagar = parcelasDto.Sum(p => p.Valor);

        return new EmprestimoDetalhadoResponseDto(
            e.Id, e.ClienteId, e.ContaId, e.ValorSolicitado, e.TaxaJurosMensal,
            e.QuantidadeParcelas, e.Status, e.MotivoRecusa, e.DataSolicitacao,
            totalAPagar, parcelasDto
        );
    }
}