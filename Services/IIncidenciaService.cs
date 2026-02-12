using GesFincas.Models;

namespace GesFincas.Services;

public interface IIncidenciaService {
    Task<IEnumerable<Incidencia>> ListarIncidencias();
    Task<int> ReportarIncidencia(Incidencia incidencia);
    Task<bool> CambiarEstado(int id, string nuevoEstado);
    Task<IEnumerable<Incidencia>> ListarIncidenciasPorPiso(int idPiso);
}