using Microsoft.AspNetCore.Mvc;
using ReembolsoExpress.Api.Models.DTOs;
using ReembolsoExpress.Api.Services.Interfaces;

namespace ReembolsoExpress.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DespesasController : ControllerBase
{
    private readonly IDespesaService _despesaService;

    public DespesasController(IDespesaService despesaService)
    {
        _despesaService = despesaService;
    }

    [HttpPost]
    public async Task<ActionResult<DespesaResponseDto>> Post([FromBody] DespesaRequestDto request)
    {
        var resultado = await _despesaService.RegistrarDespesaAsync(request);
        return CreatedAtAction(nameof(Post), new { id = resultado.Id }, resultado);
    }
}