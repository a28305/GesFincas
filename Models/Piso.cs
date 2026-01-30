namespace GesFincas.Models;

public class Piso {
    public int Id_piso { get; set; } // Coincide con tu PK
    public string Nombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
}