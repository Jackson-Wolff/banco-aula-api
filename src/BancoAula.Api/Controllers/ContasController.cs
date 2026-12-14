using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/contas")]
public class ContasController : ControllerBase
{
    private readonly IContaService _contaService;
    private readonly IOperacaoBancariaService _operacaoService;

    public ContasController(IContaService contaService, IOperacaoBancariaService operacaoService)
    {
        _contaService = contaService;
        _operacaoService = operacaoService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ContaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AbrirConta([FromBody] AbrirContaDto dto)
    {
        var criada = await _contaService.AbrirContaAsync(dto);
        return CreatedAtAction(nameof(BuscarPorId), new { id = criada.Id }, criada);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ContaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] int? clienteId,
        [FromQuery] int? agenciaId,
        [FromQuery] TipoConta? tipo,
        [FromQuery] bool? ativa) =>
        Ok(await _contaService.ListarContasAsync(clienteId, agenciaId, tipo, ativa));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ContaDetalhadaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuscarPorId(int id) => Ok(await _contaService.BuscarPorIdAsync(id));

    [HttpPatch("{id:int}/encerrar")]
    [ProducesResponseType(typeof(ContaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Encerrar(int id) => Ok(await _contaService.EncerrarContaAsync(id));

    [HttpPost("{id:int}/depositos")]
    [ProducesResponseType(typeof(TransacaoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Depositar(int id, [FromBody] MovimentacaoDto dto)
    {
        var transacao = await _operacaoService.DepositarAsync(id, dto);
        return StatusCode(StatusCodes.Status201Created, transacao);
    }

    [HttpPost("{id:int}/saques")]
    [ProducesResponseType(typeof(TransacaoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sacar(int id, [FromBody] MovimentacaoDto dto)
    {
        var transacao = await _operacaoService.SacarAsync(id, dto);
        return StatusCode(StatusCodes.Status201Created, transacao);
    }

    [HttpGet("{id:int}/extrato")]
    [ProducesResponseType(typeof(ExtratoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarExtrato(
        int id,
        [FromQuery] DateTime? de,
        [FromQuery] DateTime? ate,
        [FromQuery] TipoTransacao? tipo) =>
        Ok(await _operacaoService.ConsultarExtratoAsync(id, de, ate, tipo));
}