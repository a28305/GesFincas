using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ReservasController : ControllerBase {
    private readonly IReservaService _service;
    public ReservasController(IReservaService service) => _service = service;

    [HttpGet("zonas")]
    public async Task<IActionResult> GetZonas() => Ok(await _service.ListarZonas());

    [HttpPost]
    public async Task<IActionResult> Reservar([FromBody] Reserva reserva) {
        var resultado = await _service.ReservarEspacio(reserva);
        if (resultado.Contains("ocupada")) return BadRequest(resultado);
        return Ok(resultado);
    }
}