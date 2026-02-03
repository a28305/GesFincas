namespace GesFincas.Models;

public class ZonaComun {
    public int Id_zona { get; set; }
    public string Nombre { get; set; } = string.Empty; 
    public string Descripcion { get; set; } = string.Empty;
    public int Capacidad_max { get; set; } // Antes era 'AforoMaximo'
}