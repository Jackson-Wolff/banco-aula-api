using BancoAula.Api.Dtos;
using BancoAula.Api.Models.Enums;
using BancoAula.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/emprestimos")]
public class EmprestimosController : ControllerBase
{
    private readonly IEmprestimoService _service;
    public EmprestimosController(IEmprestimoService service) => _service = service;

    [HttpPost]
    [ProducesResponseType(typeof(EmprestimoDetalhadoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Solicitar([FromBody] SolicitarEmprestimoDto dto)
    {
        var emprestimo = await _service.SolicitarEmprestimoAsync(dto);
        return CreatedAtAction(nameof(BuscarPorId), new { id = emprestimo.Id }, emprestimo);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<EmprestimoResumoResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] int? clienteId,
        [FromQuery] StatusEmprestimo? status) =>
        Ok(await _service.ListarEmprestimosAsync(clienteId, status));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmprestimoDetalhadoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuscarPorId(int id) => Ok(await _service.BuscarPorIdAsync(id));

    [HttpPost("{id:int}/parcelas/{numero:int}/pagamento")]
    [ProducesResponseType(typeof(ParcelaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PagarParcela(int id, int numero) =>
        Ok(await _service.PagarParcelaAsync(id, numero));
}