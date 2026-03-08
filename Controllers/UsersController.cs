using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using GesFincas.Models;
using GesFincas.Services;
using System.Security.Claims;

namespace GesFincas.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsersController : ControllerBase {
    private readonly IUserService _userService;
    private readonly string _connectionString;

    public UsersController(IUserService userService, IConfiguration config) {
        _userService = userService;
        _connectionString = config.GetConnectionString("GesFincasDB")!;
    }

    // ── Solo admin ──────────────────────────────────────────────────
    [HttpGet]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Get() => Ok(await _userService.ListarTodos());

    [HttpDelete("{id}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> Delete(int id) => Ok(await _userService.EliminarUsuario(id));

    // ── GET /{id} — admin puede ver cualquiera, usuario solo el suyo ──
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id) {
        // Admin puede ver cualquier usuario; vecino solo el suyo
        if (!EsAdmin() && !EsMiPropioId(id)) return Forbid();

        using var conn = new SqlConnection(_connectionString);
        var sql = "SELECT id_user, name, email, role FROM Users WHERE id_user = @id";
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync()) return NotFound();
        return Ok(new {
            id_user = (int)reader["id_user"],
            name    = reader["name"]?.ToString() ?? "",
            email   = reader["email"]?.ToString() ?? "",
            role    = reader["role"]?.ToString() ?? ""
        });
    }

    // ── PATCH /{id}/nombre ──────────────────────────────────────────
    [HttpPatch("{id}/nombre")]
    public async Task<IActionResult> CambiarNombre(int id, [FromBody] string nuevoNombre) {
        if (!EsMiPropioId(id)) return Forbid();
        if (string.IsNullOrWhiteSpace(nuevoNombre))
            return BadRequest(new { error = "El nombre no puede estar vacío" });

        using var conn = new SqlConnection(_connectionString);
        using var cmd = new SqlCommand("UPDATE Users SET name = @n WHERE id_user = @id", conn);
        cmd.Parameters.AddWithValue("@n",  nuevoNombre.Trim());
        cmd.Parameters.AddWithValue("@id", id);
        await conn.OpenAsync();
        var rows = await cmd.ExecuteNonQueryAsync();
        if (rows == 0) return NotFound(new { error = "Usuario no encontrado" });
        return Ok(new { mensaje = "Nombre actualizado correctamente" });
    }

    // ── PATCH /{id}/password ────────────────────────────────────────
    [HttpPatch("{id}/password")]
    public async Task<IActionResult> CambiarPassword(int id, [FromBody] CambiarPasswordRequest req) {
        if (!EsMiPropioId(id)) return Forbid();
        if (string.IsNullOrWhiteSpace(req.PasswordActual) || string.IsNullOrWhiteSpace(req.PasswordNueva))
            return BadRequest(new { error = "Todos los campos son obligatorios" });

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        // Leer password actual de BD
        // ⚠️ Ajusta "password" si tu columna tiene otro nombre
        using var cmdCheck = new SqlCommand("SELECT password FROM Users WHERE id_user = @id", conn);
        cmdCheck.Parameters.AddWithValue("@id", id);
        var passActualBD = (await cmdCheck.ExecuteScalarAsync())?.ToString();

        if (passActualBD == null)
            return NotFound(new { error = "Usuario no encontrado" });

        // Comparar — si usas BCrypt sustituye esto por:
        // if (!BCrypt.Net.BCrypt.Verify(req.PasswordActual, passActualBD))
        if (passActualBD != req.PasswordActual)
            return BadRequest(new { error = "Contraseña actual incorrecta" });

        // Guardar nueva — con BCrypt: BCrypt.Net.BCrypt.HashPassword(req.PasswordNueva)
        using var cmdUpdate = new SqlCommand("UPDATE Users SET password = @p WHERE id_user = @id", conn);
        cmdUpdate.Parameters.AddWithValue("@p",  req.PasswordNueva);
        cmdUpdate.Parameters.AddWithValue("@id", id);
        await cmdUpdate.ExecuteNonQueryAsync();

        return Ok(new { mensaje = "Contraseña actualizada correctamente" });
    }

    // ── Helpers ────────────────────────────────────────────────────
    private bool EsMiPropioId(int id) {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                 ?? User.FindFirst("sub")?.Value
                 ?? User.FindFirst("userId")?.Value;
        return int.TryParse(claim, out int tokenId) && tokenId == id;
    }

    private bool EsAdmin() => User.IsInRole("admin");
}

public class CambiarPasswordRequest {
    public string PasswordActual { get; set; } = string.Empty;
    public string PasswordNueva  { get; set; } = string.Empty;
}