using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class ReservaService : IReservaService {
    private readonly IReservaRepository _repo;
    public ReservaService(IReservaRepository repo) => _repo = repo;

    public async Task<IEnumerable<ZonaComun>> ListarZonas() => await _repo.GetZonasComunes();

    public async Task<string> ReservarEspacio(Reserva reserva) {
        var disponible = await _repo.ComprobarDisponibilidad(reserva.Id_zona, reserva.Fecha_reserva, reserva.Hora_inicio);
        if (!disponible) return "La zona ya está ocupada en ese horario.";
        
        await _repo.CrearReserva(reserva);
        return "Reserva realizada con éxito.";
    }
}