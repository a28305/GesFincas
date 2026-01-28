namespace Gesfincas.Models;

public class Proveedor {
    public int Id_proveedor { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
    public string Calificacion { get; set; } = string.Empty; // Según tu diagrama
}