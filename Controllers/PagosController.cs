using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PagosController : ControllerBase {
    private readonly IPagoService _service;
    public PagosController(IPagoService service) => _service = service;

    [HttpGet("mis-pagos/{userId}")]
    public async Task<IActionResult> GetMyPayments(int userId) => 
        Ok(await _service.ObtenerPagosUsuario(userId));

    [HttpPost("{id}/pagar")]
    public async Task<IActionResult> Pay(int id) => Ok(await _service.PagarCuota(id));
}