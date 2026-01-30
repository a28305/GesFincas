using GesFincas.Models;

namespace Gesfincas.Repositories;

public interface IZonaComunRepository {
    Task<IEnumerable<ZonaComun>> GetAll();
    Task<ZonaComun?> GetById(int id);
}