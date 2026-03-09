namespace GesFincas.Models;

public class ZonaComun {
    public int Id_zona { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int Capacidad_max { get; set; }
    public string Foto_url { get; set; } = string.Empty;
    public int? Id_piso { get; set; }
}