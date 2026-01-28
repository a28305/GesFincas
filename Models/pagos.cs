namespace Models;
public class pagos {
    public int Id { get; set; }
    public string Concepto { get; set; } = string.Empty; // Ej: "Comunidad Enero"
    public decimal Importe { get; set; }
    public DateTime FechaEmision { get; set; }
    public bool Pagado { get; set; } = false; // Estado del pago
    public int UsuarioId { get; set; }
}