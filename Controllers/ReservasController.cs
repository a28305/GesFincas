using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;
namespace GesFincas.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ReservasController : ControllerBase {
    private readonly IReservaService _service;
    public ReservasController(IReservaService service) => _service = service;

    [HttpGet("zonas")]
    public async Task<IActionResult> GetZonas() => Ok(await _service.ListarZonas());

    [HttpGet("usuario/{userId}")]
    public async Task<IActionResult> GetByUsuario(int userId) => 
        Ok(await _service.ObtenerReservasUsuario(userId));

    // NUEVO: Consultar horarios ocupados de una zona en una fecha
    [HttpGet("ocupados/{idZona}/{fecha}")]
    public async Task<IActionResult> GetOcupados(int idZona, string fecha) =>
        Ok(await _service.ObtenerHorariosOcupados(idZona, fecha));

    [HttpPost]
    public async Task<IActionResult> Reservar([FromBody] Reserva reserva) {
        var resultado = await _service.ReservarEspacio(reserva);
        if (resultado.Contains("ocupada")) return BadRequest(resultado);
        return Ok(resultado);
    }
}