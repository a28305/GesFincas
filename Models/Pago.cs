namespace GesFincas.Models;

public class Pago {
    public int Id_pago { get; set; } 
    public string Concepto { get; set; } = string.Empty;
    public decimal Cantidad { get; set; } 
    public DateTime FechaEmision { get; set; } = DateTime.Now;
    public string Estado { get; set; } = "Pendiente";
    public int Id_user { get; set; } 
}