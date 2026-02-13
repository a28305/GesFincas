namespace GesFincas.Models.Dto;

public class MiPisoDto {
    public string Nombre { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string? Bloque { get; set; }
    public string? Puerta { get; set; }
}