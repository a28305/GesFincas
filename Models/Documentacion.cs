namespace GesFincas.Models;

public class Documentacion {
    public int Id_documento { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Categoria { get; set; } = "General";
    public string Descripcion { get; set; } = string.Empty;
    public string Archivo_url { get; set; } = string.Empty;
    public DateTime Fecha_subida { get; set; } = DateTime.Now;
    public string? Tamaño { get; set; }
    public int? Id_piso { get; set; }
}