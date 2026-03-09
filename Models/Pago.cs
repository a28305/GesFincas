namespace GesFincas.Models;

public class Pago {
    public int Id_pago { get; set; }
    public string Concepto { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public DateTime FechaEmision { get; set; } = DateTime.Now;
    public DateTime? FechaVencimiento { get; set; }
    public DateTime? FechaPago { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public int Id_user { get; set; }
    public int? Id_piso { get; set; }
}