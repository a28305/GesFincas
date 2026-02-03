using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

[Route("api/[controller]")]
[ApiController]
public class ZonasComunesController : ControllerBase {
    private readonly IZonaComunService _service;
    public ZonasComunesController(IZonaComunService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _service.ListarZonas());

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Post([FromBody] ZonaComun zona) => Ok(await _service.CrearZona(zona));
}