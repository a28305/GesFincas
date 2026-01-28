namespace Models;
public class Anuncio {
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public DateTime FechaPublicacion { get; set; } = DateTime.Now;
    public string Prioridad { get; set; } = "Baja"; // Ej: "Urgente", "Informativa"
}