using GesFincas.Models;

namespace GesFincas.Services;

public interface IPagoService {
    Task<IEnumerable<Pago>> ObtenerPagosUsuario(int userId);
    Task<bool> PagarCuota(int idPago);
}