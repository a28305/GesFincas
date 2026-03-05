using GesFincas.Models;

namespace GesFincas.Services;

public interface IReservaService {
    Task<IEnumerable<ZonaComun>> ListarZonas();
    Task<string> ReservarEspacio(Reserva reserva);
    Task<IEnumerable<object>> ObtenerReservasUsuario(int userId);
    Task<IEnumerable<string>> ObtenerHorariosOcupados(int idZona, string fecha);
}