using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IZonaComunRepository {
    Task<IEnumerable<ZonaComun>> GetAll();
    Task<ZonaComun?> GetById(int id);
    Task<int> Create(ZonaComun zona);
    Task<bool> Delete(int id);
}