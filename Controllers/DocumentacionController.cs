using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

namespace GesFincas.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DocumentacionController : ControllerBase {
    private readonly IDocumentacionService _service;
    public DocumentacionController(IDocumentacionService service) => _service = service;

    [HttpGet("piso/{idPiso}")]
    public async Task<IActionResult> GetByPiso(int idPiso) =>
        Ok(await _service.ObtenerPorPiso(idPiso));

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Post([FromBody] Documentacion doc) {
        var id = await _service.CrearDocumento(doc);
        return Ok(new { id_documento = id });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id) => Ok(await _service.EliminarDocumento(id));
}