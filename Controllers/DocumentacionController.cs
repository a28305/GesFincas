using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DocumentacionController : ControllerBase {
    private readonly IDocumentacionService _service;
    public DocumentacionController(IDocumentacionService service) => _service = service;

    [HttpGet("piso/{idPiso}")]
    public async Task<IActionResult> GetByPiso(int idPiso) => Ok(await _service.ObtenerDocumentosPiso(idPiso));

    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Post([FromBody] Documentacion doc) => Ok(await _service.SubirArchivo(doc));
}