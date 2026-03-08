using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IMensajeRepository {
    Task<IEnumerable<Mensaje>> GetByPiso(int idPiso, int limit = 50);
    Task<int> Create(Mensaje msg);
}