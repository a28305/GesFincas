namespace GesFincas.Models;

public class Incidencia {
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Estado { get; set; } = "Pendiente"; //
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public int UsuarioId { get; set; } // Relación con Users
}