namespace GesFincas.Models;
public class ZonaComun {
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty; // Ej: "Piscina"
    public string Descripcion { get; set; } = string.Empty;
    public int AforoMaximo { get; set; } // Según tu tabla Zonas_Comunes
}