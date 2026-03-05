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

    public async Task<IEnumerable<object>> ObtenerReservasUsuario(int userId) => 
        await _repo.GetByUsuario(userId);

    public async Task<IEnumerable<string>> ObtenerHorariosOcupados(int idZona, string fecha) =>
        await _repo.GetHorariosOcupados(idZona, DateTime.Parse(fecha));
}