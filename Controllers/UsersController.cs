using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GesFincas.Models;
using GesFincas.Services;

namespace GesFincas.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "admin")]
public class UsersController : ControllerBase {
    private readonly IUserService _userService; // ¡Ahora usamos el servicio correcto!

    public UsersController(IUserService userService) {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _userService.ListarTodos());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) => Ok(await _userService.ObtenerPorId(id));

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) => Ok(await _userService.EliminarUsuario(id));
}