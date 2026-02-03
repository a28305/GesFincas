namespace GesFincas.Models;

public class Reserva {
    public int Id_reserva { get; set; } 
    public int Id_user { get; set; }    
    public int Id_zona { get; set; }   
    public DateTime Fecha_reserva { get; set; }
    public string Hora_inicio { get; set; } = string.Empty; 
    public string Hora_fin { get; set; } = string.Empty;   
}