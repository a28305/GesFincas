using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

[Route("api/[controller]")]
[ApiController]
[Authorize] // Tienes que estar logueado para reportar algo
public class IncidenciasController : ControllerBase {
    private readonly IIncidenciaService _service;
    public IncidenciasController(IIncidenciaService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "admin")] // Solo el admin ve todas las quejas
    public async Task<IActionResult> GetAll() => Ok(await _service.ListarIncidencias());

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Incidencia incidencia) {
        var id = await _service.ReportarIncidencia(incidencia);
        return Ok(new { id = id, mensaje = "Incidencia reportada correctamente" });
    }

    [HttpPatch("{id}/estado")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> PatchEstado(int id, [FromBody] string nuevoEstado) => 
        Ok(await _service.CambiarEstado(id, nuevoEstado));
}