using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

namespace GesFincas.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize] // 1. Ahora cualquier usuario logueado (admin o vecino) puede entrar
public class PisosController : ControllerBase {
    private readonly IPisoService _service;
    public PisosController(IPisoService service) => _service = service;

    // 2. Permitimos que los vecinos vean la lista de pisos para elegir el suyo
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.ListarTodos());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await _service.ObtenerPorId(id));

    // 3. Este es el que usará Daniel desde Vue para guardarse en la tabla intermedia
    [HttpPost("asignar-vecino")]
    public async Task<IActionResult> AsignarVecino([FromBody] UserPiso relacion) {
        // En un TFG, aquí podrías validar que el UserID de la relación 
        // sea el mismo que el del usuario que está logueado por seguridad.
        var exito = await _service.AsignarVecinoAPiso(relacion);
        return exito ? Ok("Vecino asignado correctamente") : BadRequest("Error al asignar");
    }

    // 4. Bloqueamos acciones sensibles: Solo el admin puede ver la lista de vecinos de un piso
    [HttpGet("{id}/vecinos")]
    [Authorize(Roles = "admin")] 
    public async Task<IActionResult> GetVecinos(int id) => Ok(await _service.ObtenerVecinosDePiso(id));
    [HttpPost]
[Authorize(Roles = "admin")] // Solo el token con rol admin pasará
public async Task<IActionResult> Create([FromBody] Piso nuevoPiso) {
    var exito = await _service.CrearPiso(nuevoPiso); 
    return exito ? Ok("Piso creado correctamente") : BadRequest("Error al crear el piso");
    
}
[HttpGet("mi-vivienda/{userId}")]
public async Task<IActionResult> GetMiVivienda(int userId) {
    var vivienda = await _service.ObtenerPisoPorUsuario(userId);
    if (vivienda == null) return NotFound("No se encontró vivienda asignada");
    
    return Ok(vivienda);
}
[HttpDelete("{id}")]
[Authorize(Roles = "admin")]
public async Task<IActionResult> Delete(int id) {
    try {
        var exito = await _service.EliminarPiso(id);
        return exito ? Ok("Piso eliminado") : NotFound("Piso no encontrado");
    } catch {
        return BadRequest("No se puede eliminar: tiene datos asociados");
    }
}
}