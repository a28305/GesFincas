using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;
namespace GesFincas.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ZonasComunesController : ControllerBase {
    private readonly IZonaComunService _service;
    public ZonasComunesController(IZonaComunService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _service.ListarZonas());

    [HttpGet("piso/{idPiso}")]
    [Authorize]
    public async Task<IActionResult> GetByPiso(int idPiso) => Ok(await _service.ListarPorPiso(idPiso));

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Post([FromBody] ZonaComun zona) => Ok(await _service.CrearZona(zona));

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id) => Ok(await _service.EliminarZona(id));
}