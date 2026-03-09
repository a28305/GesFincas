using GesFincas.Models;

namespace GesFincas.Services;

public interface IZonaComunService {
    Task<IEnumerable<ZonaComun>> ListarZonas();
    Task<IEnumerable<ZonaComun>> ListarPorPiso(int idPiso);
    Task<int> CrearZona(ZonaComun zona);
    Task<bool> EliminarZona(int id);
}