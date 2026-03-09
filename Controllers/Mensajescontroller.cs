using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

namespace GesFincas.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class MensajesController : ControllerBase {
    private readonly IMensajeService _service;
    public MensajesController(IMensajeService service) => _service = service;

    [HttpGet("piso/{idPiso}")]
    public async Task<IActionResult> GetByPiso(int idPiso) =>
        Ok(await _service.ObtenerPorPiso(idPiso));

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Mensaje msg) {
        var id = await _service.EnviarMensaje(msg);
        return Ok(new { id_mensaje = id });
    }
}