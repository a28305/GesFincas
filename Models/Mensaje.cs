namespace GesFincas.Models;

public class Mensaje {
    public int Id_mensaje { get; set; }
    public string Contenido { get; set; } = string.Empty;
    public DateTime Fecha_envio { get; set; } = DateTime.Now;
    public int Id_user { get; set; }
    public int Id_piso { get; set; }
    public string Nombre_usuario { get; set; } = string.Empty;
}