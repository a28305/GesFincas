using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

namespace Gesfincas.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AnunciosController : ControllerBase {
    private readonly IAnuncioService _service;
    public AnunciosController(IAnuncioService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _service.ObtenerTodos());

    // NUEVO: Obtener anuncios por piso
    [HttpGet("piso/{idPiso}")]
    [Authorize]
    public async Task<IActionResult> GetByPiso(int idPiso) => 
        Ok(await _service.ObtenerPorPiso(idPiso));

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Post([FromBody] Anuncio anuncio) {
        var id = await _service.CrearAnuncio(anuncio);
        return CreatedAtAction(nameof(Get), new { id = id }, anuncio);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id) => Ok(await _service.EliminarAnuncio(id));
}