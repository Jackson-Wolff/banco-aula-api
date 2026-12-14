using BancoAula.Api.Dtos;
using BancoAula.Api.Exceptions;
using BancoAula.Api.Models.Entities;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Repositories;

namespace BancoAula.Api.Services;

public class CartaoService : ICartaoService
{
    private readonly ICartaoRepository _cartaoRepository;
    private readonly IContaRepository _contaRepository;
    private readonly ITransacaoRepository _transacaoRepository;

    public CartaoService(
        ICartaoRepository cartaoRepository,
        IContaRepository contaRepository,
        ITransacaoRepository transacaoRepository)
    {
        _cartaoRepository = cartaoRepository;
        _contaRepository = contaRepository;
        _transacaoRepository = transacaoRepository;
    }

    public async Task<CartaoResponseDto> EmitirCartaoAsync(SolicitarCartaoDto dto)
    {
        var conta = await _contaRepository.BuscarPorIdAsync(dto.ContaId)
            ?? throw new NaoEncontradoException($"Conta com Id {dto.ContaId} não encontrada.");

        if (!conta.Ativa)
            throw new NegocioException("Não é possível emitir cartão de crédito para uma conta inativa.");

        if (conta.Tipo == TipoConta.Salario)
            throw new NegocioException("Contas do tipo Salário não permitem emissão de cartão de crédito.");

        string numeroGerado;
        do
        {
            numeroGerado = GerarNumeroCartao();
        } while (await _cartaoRepository.NumeroExisteAsync(numeroGerado));

        var cartao = new Cartao
        {
            ContaId = dto.ContaId,
            Numero = numeroGerado,
            NomeImpresso = dto.NomeImpresso.Trim().ToUpperInvariant(),
            Limite = dto.Limite,
            LimiteDisponivel = dto.Limite,
            Status = StatusCartao.Ativo,
            DataEmissao = DateTime.UtcNow
        };

        _cartaoRepository.Adicionar(cartao);
        await _cartaoRepository.SalvarAlteracoesAsync();

        return MapearCartao(cartao);
    }

    public async Task<List<CartaoResponseDto>> ListarCartoesAsync(int? contaId)
    {
        var lista = await _cartaoRepository.ListarPorContaAsync(contaId);
        return lista.Select(MapearCartao).ToList();
    }

    public async Task<CartaoResponseDto> BuscarPorIdAsync(int id)
    {
        var cartao = await _cartaoRepository.BuscarPorIdAsync(id)
            ?? throw new NaoEncontradoException($"Cartão com Id {id} não encontrado.");

        return MapearCartao(cartao);
    }

    public async Task<FaturaResponseDto> RegistrarCompraAsync(int cartaoId, CompraCartaoDto dto)
    {
        var cartao = await _cartaoRepository.BuscarPorIdComComprasAsync(cartaoId)
            ?? throw new NaoEncontradoException($"Cartão com Id {cartaoId} não encontrado.");

        if (!cartao.Conta.Ativa)
            throw new NegocioException("A conta vinculada ao cartão está inativa.");

        if (cartao.Status != StatusCartao.Ativo)
            throw new NegocioException("O cartão não está ativo para novas compras.");

        if (cartao.LimiteDisponivel < dto.Valor)
            throw new NegocioException("Limite disponível insuficiente no cartão.");

        int totalParcelas = dto.Parcelas < 1 ? 1 : dto.Parcelas;
        decimal valorBaseParcela = Math.Round(dto.Valor / totalParcelas, 2);
        decimal diferencaCentavos = dto.Valor - (valorBaseParcela * totalParcelas);
        var agora = DateTime.UtcNow;

        for (int p = 1; p <= totalParcelas; p++)
        {
            decimal valorParcela = p == 1 ? valorBaseParcela + diferencaCentavos : valorBaseParcela;
            var compra = new CompraCartao
            {
                CartaoId = cartao.Id,
                Descricao = totalParcelas > 1 ? $"{dto.Descricao.Trim()} ({p}/{totalParcelas})" : dto.Descricao.Trim(),
                Valor = valorParcela,
                DataCompra = agora,
                Paga = false
            };

            cartao.Compras.Add(compra);
            _cartaoRepository.AdicionarCompra(compra);
        }

        cartao.LimiteDisponivel -= dto.Valor;
        await _cartaoRepository.SalvarAlteracoesAsync();

        return MapearFatura(cartao);
    }

    public async Task<FaturaResponseDto> ConsultarFaturaAsync(int cartaoId)
    {
        var cartao = await _cartaoRepository.BuscarPorIdComComprasAsync(cartaoId)
            ?? throw new NaoEncontradoException($"Cartão com Id {cartaoId} não encontrado.");

        return MapearFatura(cartao);
    }

    public async Task<CartaoResponseDto> PagarFaturaAsync(int cartaoId, PagarFaturaDto? dto)
    {
        var cartao = await _cartaoRepository.BuscarPorIdComComprasAsync(cartaoId)
            ?? throw new NaoEncontradoException($"Cartão com Id {cartaoId} não encontrado.");

        var comprasPendentes = cartao.Compras.Where(c => !c.Paga).ToList();
        if (comprasPendentes.Count == 0)
            throw new NegocioException("Não há compras pendentes na fatura deste cartão.");

        decimal valorFatura = comprasPendentes.Sum(c => c.Valor);

        if (dto?.ValorPago != null && dto.ValorPago.Value != valorFatura)
            throw new NegocioException($"O pagamento deve ser realizado no valor integral da fatura atual (R$ {valorFatura:F2}).");

        if (!cartao.Conta.Ativa)
            throw new NegocioException("A conta vinculada ao cartão está inativa.");

        if (cartao.Conta.Saldo < valorFatura)
            throw new NegocioException("Saldo insuficiente.");

        cartao.Conta.Saldo -= valorFatura;
        cartao.LimiteDisponivel += valorFatura;

        foreach (var compra in comprasPendentes)
            compra.Paga = true;

        _transacaoRepository.Adicionar(new Transacao
        {
            ContaId = cartao.ContaId,
            Descricao = $"Pagamento de fatura do cartão final {cartao.Numero[^4..]}",
            Tipo = TipoTransacao.PagamentoFatura,
            Valor = valorFatura,
            DataHora = DateTime.UtcNow
        });

        await _cartaoRepository.SalvarAlteracoesAsync();

        return MapearCartao(cartao);
    }

    public async Task<CartaoResponseDto> AlterarBloqueioAsync(int cartaoId, bool bloquear)
    {
        var cartao = await _cartaoRepository.BuscarPorIdAsync(cartaoId)
            ?? throw new NaoEncontradoException($"Cartão com Id {cartaoId} não encontrado.");


        var novoStatus = bloquear ? StatusCartao.Bloqueado : StatusCartao.Ativo;
        if (cartao.Status == novoStatus)
            throw new NegocioException(bloquear ? "O cartão já se encontra bloqueado." : "O cartão já se encontra ativo.");

        cartao.Status = novoStatus;
        await _cartaoRepository.SalvarAlteracoesAsync();

        return MapearCartao(cartao);
    }

    private static string GerarNumeroCartao()
    {
        var random = Random.Shared;
        return $"4{random.Next(100, 999)}{random.Next(1000, 9999)}{random.Next(1000, 9999)}{random.Next(1000, 9999)}";
    }

    private static string MascararNumero(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero) || numero.Length < 4)
            return "****";

        return $"**** **** **** {numero[^4..]}";
    }

    private static CartaoResponseDto MapearCartao(Cartao c) =>
        new(c.Id, c.ContaId, MascararNumero(c.Numero), c.NomeImpresso, c.Limite, c.LimiteDisponivel, c.Status, c.DataEmissao);

    private static FaturaResponseDto MapearFatura(Cartao c)
    {
        var pendentes = c.Compras
            .Where(x => !x.Paga)
            .OrderBy(x => x.DataCompra)
            .ThenBy(x => x.Id)
            .Select(x => new CompraCartaoResponseDto(x.Id, x.Descricao, x.Valor, x.DataCompra, x.Paga))
            .ToList();

        return new FaturaResponseDto(
            c.Id,
            MascararNumero(c.Numero),
            pendentes.Sum(p => p.Valor),
            c.Limite,
            c.LimiteDisponivel,
            pendentes
        );
    }
}