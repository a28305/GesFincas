using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IPagoRepository {
    Task<IEnumerable<Pago>> GetByUsuario(int userId);
    Task<IEnumerable<object>> GetByPiso(int idPiso);
    Task<int> Create(Pago pago);
    Task<bool> MarcarPagado(int idPago);
    Task<bool> Delete(int idPago);
}