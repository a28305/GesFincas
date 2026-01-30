using GesFincas.Models;

namespace GesFincas.Repositories;
public interface IIncidenciaRepository {
    Task<IEnumerable<Incidencia>> GetAll();
    Task<int> Create(Incidencia incidencia);
    Task<bool> UpdateEstado(int id, string nuevoEstado);
}