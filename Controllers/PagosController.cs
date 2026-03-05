using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

namespace GesFincas.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PagosController : ControllerBase {
    private readonly IPagoService _service;
    public PagosController(IPagoService service) => _service = service;

    [HttpGet("usuario/{userId}")]
    public async Task<IActionResult> GetByUsuario(int userId) =>
        Ok(await _service.ObtenerPorUsuario(userId));

    [HttpGet("piso/{idPiso}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> GetByPiso(int idPiso) =>
        Ok(await _service.ObtenerPorPiso(idPiso));

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Post([FromBody] Pago pago) {
        var id = await _service.CrearPago(pago);
        return Ok(new { id_pago = id });
    }

    [HttpPatch("{id}/pagar")]
    public async Task<IActionResult> Pagar(int id) {
        var ok = await _service.MarcarPagado(id);
        if (!ok) return NotFound("Pago no encontrado");
        return Ok("Pago registrado correctamente");
    }

    // NUEVO: Admin elimina un pago
    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id) =>
        Ok(await _service.EliminarPago(id));
}