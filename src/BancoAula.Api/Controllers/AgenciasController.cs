using BancoAula.Api.Dtos;
using BancoAula.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/agencias")]
public class AgenciasController : ControllerBase
{
    private readonly IAgenciaService _service;
    public AgenciasController(IAgenciaService service) => _service = service;

    [HttpGet]
    [ProducesResponseType(typeof(List<AgenciaResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar() => Ok(await _service.ListarTodasAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(AgenciaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuscarPorId(int id) => Ok(await _service.BuscarPorIdAsync(id));

    [HttpPost]
    [ProducesResponseType(typeof(AgenciaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarAgenciaDto dto)
    {
        var criada = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(BuscarPorId), new { id = criada.Id }, criada);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(AgenciaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarAgenciaDto dto) =>
        Ok(await _service.AtualizarAsync(id, dto));

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remover(int id)
    {
        await _service.RemoverAsync(id);
        return NoContent();
    }
}