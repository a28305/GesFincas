
 namespace Models;

    

public class Reserva {
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int ZonaId { get; set; }
    public DateTime FechaReserva { get; set; }
    public string TramoHorario { get; set; } = string.Empty; // Ej: "10:00 - 12:00"
}