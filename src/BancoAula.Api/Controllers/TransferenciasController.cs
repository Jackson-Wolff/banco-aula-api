using BancoAula.Api.Dtos;
using BancoAula.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace BancoAula.Api.Controllers;

[ApiController]
[Route("api/transferencias")]
public class TransferenciasController : ControllerBase
{
    private readonly IOperacaoBancariaService _operacaoService;
    public TransferenciasController(IOperacaoBancariaService operacaoService) => _operacaoService = operacaoService;

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transferir([FromBody] TransferenciaDto dto)
    {
        await _operacaoService.TransferirAsync(dto);
        return StatusCode(StatusCodes.Status201Created, new { mensagem = "Transferência realizada com sucesso." });
    }
}