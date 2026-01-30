using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IReservaRepository {
    Task<IEnumerable<ZonaComun>> GetZonasComunes();
    Task<bool> ComprobarDisponibilidad(int idZona, DateTime fecha, string tramo);
    Task<int> CrearReserva(Reserva reserva);
}