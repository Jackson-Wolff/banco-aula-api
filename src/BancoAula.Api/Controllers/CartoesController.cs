using BancoAula.Api.Dtos;
using BancoAula.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/cartoes")]
public class CartoesController : ControllerBase
{
    private readonly ICartaoService _service;
    public CartoesController(ICartaoService service) => _service = service;

    [HttpPost]
    [ProducesResponseType(typeof(CartaoResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Emitir([FromBody] SolicitarCartaoDto dto)
    {
        var cartao = await _service.EmitirCartaoAsync(dto);
        return CreatedAtAction(nameof(BuscarPorId), new { id = cartao.Id }, cartao);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<CartaoResponseDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar([FromQuery] int? contaId) =>
        Ok(await _service.ListarCartoesAsync(contaId));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(CartaoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BuscarPorId(int id) =>
        Ok(await _service.BuscarPorIdAsync(id));

    [HttpPost("{id:int}/compras")]
    [ProducesResponseType(typeof(FaturaResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RegistrarCompra(int id, [FromBody] CompraCartaoDto dto)
    {
        var fatura = await _service.RegistrarCompraAsync(id, dto);
        return StatusCode(StatusCodes.Status201Created, fatura);
    }

    [HttpGet("{id:int}/fatura")]
    [ProducesResponseType(typeof(FaturaResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarFatura(int id) =>
        Ok(await _service.ConsultarFaturaAsync(id));

    [HttpPost("{id:int}/fatura/pagamento")]
    [ProducesResponseType(typeof(CartaoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PagarFatura(int id, [FromBody] PagarFaturaDto? dto = null) =>
        Ok(await _service.PagarFaturaAsync(id, dto));

    [HttpPatch("{id:int}/bloquear")]
    [ProducesResponseType(typeof(CartaoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Bloquear(int id) =>
        Ok(await _service.AlterarBloqueioAsync(id, true));

    [HttpPatch("{id:int}/desbloquear")]
    [ProducesResponseType(typeof(CartaoResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Desbloquear(int id) =>
        Ok(await _service.AlterarBloqueioAsync(id, false));
}