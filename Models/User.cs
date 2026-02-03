namespace GesFincas.Models;

public class User {
    public int Id_user { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "vecino"; // Roles definidos en tu Roles.cs
    public string? Piso { get; set; } // Opcional, según tu tabla Users
}