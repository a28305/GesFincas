namespace GesFincas.Models;

public class Proveedor {
    public int Id_proveedor { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Especialidad { get; set; } = string.Empty;
    public decimal? Calificacion { get; set; }  // Promedio 1-5, nullable si no hay votos
    public int TotalVotos { get; set; }          // Cuántos usuarios han votado
    public int? MiValoracion { get; set; }       // Voto del usuario actual (null si no votó)
}
public class ValoracionRequest {
    public int Id_proveedor { get; set; }
    public int Puntuacion { get; set; }  // 1-5
}