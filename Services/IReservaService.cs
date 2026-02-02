using GesFincas.Models;

namespace GesFincas.Services;

public interface IReservaService {
    Task<IEnumerable<ZonaComun>> ListarZonas();
    Task<string> ReservarEspacio(Reserva reserva);
}