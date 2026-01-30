using GesFincas.Models;

namespace GesFincas.Repositories;
public interface IPagoRepository {
    Task<IEnumerable<Pago>> GetByUser(int userId);
    Task<bool> MarcarComoPagado(int idPago);
}