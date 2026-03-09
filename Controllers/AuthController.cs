using Microsoft.AspNetCore.Mvc;
using GesFincas.Services;
using GesFincas.Models.Dto;
using System.Linq; // Necesario para .Any()

namespace Gesfincas.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase {
    private readonly IAuthService _authService;
    private readonly IPisoService _pisoService; // 1. Añadimos el servicio de pisos

    // 2. Lo incluimos en el constructor
    public AuthController(IAuthService authService, IPisoService pisoService) {
        _authService = authService;
        _pisoService = pisoService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(UserDtoIn userDto) {
        var result = await _authService.Register(userDto);
        if (!result) return BadRequest("El usuario ya existe o los datos son inválidos.");
        
        return Ok("Usuario registrado correctamente en GesFincas.");
    }
[HttpPost("login")]
public async Task<IActionResult> Login(LoginDto loginDto) {
    // 1. Obtener el token
    var token = await _authService.Login(loginDto);
    if (token == null) return Unauthorized("Email o contraseña incorrectos.");

    // 2. Obtener el usuario completo para tener su ID
    var user = await _authService.GetUserByEmail(loginDto.Email);
    if (user == null) return Unauthorized();

    // 3. Comprobar si tiene pisos (Usando el servicio de pisos)
    // Aquí usamos el ID del usuario para ver si tiene algo en la tabla intermedia
    var pisosDelUsuario = await _pisoService.ObtenerPisosDeUsuario(user.Id_user); 
    bool tienePisos = pisosDelUsuario != null && pisosDelUsuario.Any();

    // 4. Respuesta para Vue
    return Ok(new { 
        token = token, 
        hasPisos = tienePisos,
        userId = user.Id_user,
        role= user.Role,
        name=user.Name,
        email    = user.Email
    });
}}
