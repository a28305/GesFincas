namespace GesFincas.Models;

public class Incidencia {
    public int Id_incidencias { get; set; }
    public string Titulo { get; set; } = string.Empty; // En la DB se mapea a 'Nombre'
    public string Descripcion { get; set; } = string.Empty;
    public string Estado { get; set; } = "Pendiente";
    public string Prioridad { get; set; } = "Media"; // Añadido para el Repo
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
    public int Id_user { get; set; } // FK a Users
    public int? Id_proveedor { get; set; } // FK a Proveedores
}