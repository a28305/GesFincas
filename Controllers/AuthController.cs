using Microsoft.AspNetCore.Mvc;
using GesFincas.Services;
using GesFincas.Models.Dto;

namespace Gesfincas.Controllers;

[ApiController]
[Route("api/[controller]")] // La URL será: api/auth
public class AuthController : ControllerBase {
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(UserDtoIn userDto) {
        var result = await _authService.Register(userDto);
        if (!result) return BadRequest("El usuario ya existe o los datos son inválidos.");
        
        return Ok("Usuario registrado correctamente en GesFincas.");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto) {
        var token = await _authService.Login(loginDto);
        if (token == null) return Unauthorized("Email o contraseña incorrectos.");

        return Ok(new { token });
    }
}