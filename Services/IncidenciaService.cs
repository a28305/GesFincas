using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class IncidenciaService : IIncidenciaService {
    private readonly IIncidenciaRepository _repo;
    public IncidenciaService(IIncidenciaRepository repo) => _repo = repo;

    public async Task<IEnumerable<Incidencia>> ListarIncidencias() => await _repo.GetAll();
    public async Task<int> ReportarIncidencia(Incidencia incidencia) => await _repo.Create(incidencia);
    public async Task<bool> CambiarEstado(int id, string nuevoEstado) => await _repo.UpdateEstado(id, nuevoEstado);
}