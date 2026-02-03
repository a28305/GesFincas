using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

namespace GesFincas.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "admin")] // Solo el administrador suele gestionar los pisos
public class PisosController : ControllerBase {
    private readonly IPisoService _service;
    public PisosController(IPisoService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.ListarTodos());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await _service.ObtenerPorId(id));

    [HttpPost("asignar-vecino")]
    public async Task<IActionResult> AsignarVecino([FromBody] UserPiso relacion) {
        var exito = await _service.AsignarVecinoAPiso(relacion);
        return exito ? Ok("Vecino asignado correctamente") : BadRequest("Error al asignar");
    }

    [HttpGet("{id}/vecinos")]
    public async Task<IActionResult> GetVecinos(int id) => Ok(await _service.ObtenerVecinosDePiso(id));
}