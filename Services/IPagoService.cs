using GesFincas.Models;

namespace GesFincas.Services;

public interface IPagoService {
    Task<IEnumerable<Pago>> ObtenerPorUsuario(int userId);
    Task<IEnumerable<object>> ObtenerPorPiso(int idPiso);
    Task<int> CrearPago(Pago pago);
    Task<bool> MarcarPagado(int idPago);
    Task<bool> EliminarPago(int idPago);
}