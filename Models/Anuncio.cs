namespace GesFincas.Models;
public class Anuncio {
    public int Id_anuncio { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public DateTime FechaPublicacion { get; set; } = DateTime.Now;
    public string Prioridad { get; set; } = "Baja"; // Ej: "Urgente", "Informativa"
    public string Foto_url { get; set; } = string.Empty;
    public int? Id_piso { get; set; } 
}