using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/contas")]
public class ContasController : ControllerBase
{
    private readonly IContaService _service;
    public ContasController(IContaService service) => _service = service;

    [HttpPost]
    [ProducesResponseType(typeof(ContaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AbrirConta([FromBody] AbrirContaDto dto)
    {
        var criada = await _service.AbrirContaAsync(dto);
        return CreatedAtAction(nameof(BuscarPorId), new { id = criada.Id }, criada);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ContaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] int? clienteId,
        [FromQuery] int? agenciaId,
        [FromQuery] TipoConta? tipo,
        [FromQuery] bool? ativa) =>
        Ok(await _service.ListarContasAsync(clienteId, agenciaId, tipo, ativa));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ContaDetalhadaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuscarPorId(int id) => Ok(await _service.BuscarPorIdAsync(id));

    [HttpPatch("{id:int}/encerrar")]
    [ProducesResponseType(typeof(ContaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Encerrar(int id) => Ok(await _service.EncerrarContaAsync(id));
}