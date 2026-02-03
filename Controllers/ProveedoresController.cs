using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

[Route("api/[controller]")]
[ApiController]

public class ProveedoresController : ControllerBase {
    private readonly IProveedorService _service;
    public ProveedoresController(IProveedorService service) => _service = service;

    [HttpGet]
    [Authorize] // Cualquier usuario logueado puede ver la lista de proveedores
    public async Task<IActionResult> Get() => Ok(await _service.ListarProveedores());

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
}