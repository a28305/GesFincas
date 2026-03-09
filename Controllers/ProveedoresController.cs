using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;
using System.Security.Claims;

namespace GesFincas.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProveedoresController : ControllerBase {
    private readonly IProveedorService _service;

    public ProveedoresController(IProveedorService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get() {
        // Obtenemos el id del usuario del token JWT
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.FindFirst("sub")?.Value
                       ?? User.FindFirst("userId")?.Value;

        if (!int.TryParse(userIdClaim, out int idUser))
            return Unauthorized(new { error = "No se pudo obtener el usuario del token" });

        var lista = await _service.ListarProveedores(idUser);
        return Ok(lista);
    }

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Post([FromBody] Proveedor proveedor) {
        var id = await _service.RegistrarProveedor(proveedor);
        return Ok(new { id, mensaje = "Proveedor registrado" });
    }

    [HttpPost("vincular-piso")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> VincularPiso([FromBody] PisoProveedor relacion) {
        return Ok(await _service.VincularAPiso(relacion));
    }

    // POST /api/Proveedores/valorar
    [HttpPost("valorar")]
    public async Task<IActionResult> Valorar([FromBody] ValoracionRequest req) {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.FindFirst("sub")?.Value
                       ?? User.FindFirst("userId")?.Value;

        if (!int.TryParse(userIdClaim, out int idUser))
            return Unauthorized(new { error = "No se pudo obtener el usuario del token" });

        if (req.Puntuacion < 1 || req.Puntuacion > 5)
            return BadRequest(new { error = "Puntuación debe ser entre 1 y 5" });

        try {
            await _service.ValorarProveedor(req.Id_proveedor, idUser, req.Puntuacion);
            return Ok(new { mensaje = "Valoración guardada correctamente" });
        } catch (Exception ex) {
            return StatusCode(500, new { error = ex.Message });
        }
    }
}