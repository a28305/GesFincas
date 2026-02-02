using GesFincas.Models;


namespace GesFincas.Services;

public interface IZonaComunService {
    Task<IEnumerable<ZonaComun>> ListarZonas();
    Task<int> CrearZona(ZonaComun zona);
}

