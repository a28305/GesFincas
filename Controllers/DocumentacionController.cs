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
    private readonly IWebHostEnvironment _env;

    public DocumentacionController(IDocumentacionService service, IWebHostEnvironment env) {
        _service = service;
        _env = env;
    }

    [HttpGet("piso/{idPiso}")]
    public async Task<IActionResult> GetByPiso(int idPiso) =>
        Ok(await _service.ObtenerPorPiso(idPiso));

    // Upload archivo + crear documento
    [HttpPost("upload")]
    [Authorize(Roles = "admin")]
    [RequestSizeLimit(50_000_000)] // 50MB max
    public async Task<IActionResult> Upload([FromForm] IFormFile archivo, [FromForm] string nombre_archivo,
        [FromForm] string tipo, [FromForm] string? descripcion, [FromForm] int id_piso) {
        
        if (archivo == null || archivo.Length == 0)
            return BadRequest("No se ha enviado ningún archivo");

        // Crear carpeta uploads si no existe
        var uploadsFolder = Path.Combine(_env.ContentRootPath, "uploads");
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        // Nombre único para evitar colisiones
        var fileName = $"{Guid.NewGuid()}_{archivo.FileName}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        // Guardar archivo en disco
        using (var stream = new FileStream(filePath, FileMode.Create)) {
            await archivo.CopyToAsync(stream);
        }

        // Crear registro en BD con la URL de descarga
        var doc = new Documentacion {
            Nombre_archivo = nombre_archivo,
            Tipo = tipo,
            Descripcion = descripcion ?? "",
            Url_descarga = $"/api/Documentacion/descargar/{fileName}",
            Fecha_subida = DateTime.Now,
            Id_piso = id_piso
        };

        var id = await _service.CrearDocumento(doc);
        return Ok(new { id_documento = id, url = doc.Url_descarga });
    }

    // Crear documento solo con URL (sin archivo)
    [HttpPost]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Post([FromBody] Documentacion doc) {
        var id = await _service.CrearDocumento(doc);
        return Ok(new { id_documento = id });
    }

    // Descargar/ver archivo
    [HttpGet("descargar/{fileName}")]
    [AllowAnonymous]  // ← Añade esto para que se pueda descargar sin token
    public IActionResult Descargar(string fileName) {
        var uploadsFolder = Path.Combine(_env.ContentRootPath, "uploads");
        var filePath = Path.Combine(uploadsFolder, fileName);

        if (!System.IO.File.Exists(filePath))
            return NotFound("Archivo no encontrado");

        var contentType = GetContentType(fileName);
        return PhysicalFile(filePath, contentType, fileName);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id) => Ok(await _service.EliminarDocumento(id));

    private string GetContentType(string fileName) {
        var ext = Path.GetExtension(fileName).ToLower();
        return ext switch {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            _ => "application/octet-stream"
        };
    }
}