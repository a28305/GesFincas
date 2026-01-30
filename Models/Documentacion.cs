namespace GesFincas.Models;

public class Documentacion {
    public int Id_documentacion { get; set; }
    public string Nombre_archivo { get; set; } = string.Empty;
    public string Url_descarga { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int Id_piso { get; set; } // FK hacia Piso
}