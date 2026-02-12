using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class IncidenciaService : IIncidenciaService {
    private readonly IIncidenciaRepository _repo;
    public IncidenciaService(IIncidenciaRepository repo) => _repo = repo;

    public async Task<IEnumerable<Incidencia>> ListarIncidencias() => await _repo.GetAll();
    public async Task<int> ReportarIncidencia(Incidencia incidencia)
    {
        if (incidencia == null)
            throw new ArgumentNullException(nameof(incidencia), "La incidencia no puede ser nula");
            
        if (string.IsNullOrWhiteSpace(incidencia.Descripcion))
            throw new ArgumentException("La descripción es obligatoria", nameof(incidencia.Descripcion));
            
        if (incidencia.Id_user <= 0)
            throw new ArgumentException("Usuario no válido", nameof(incidencia.Id_user));
            
        // Validar que Id_piso sea positivo si no es null
        if (incidencia.Id_piso.HasValue && incidencia.Id_piso <= 0)
            throw new ArgumentException("Id_piso no válido", nameof(incidencia.Id_piso));
        
        return await _repo.Create(incidencia);
    }
    public async Task<bool> CambiarEstado(int id, string nuevoEstado) => await _repo.UpdateEstado(id, nuevoEstado);
    public async Task<IEnumerable<Incidencia>> ListarIncidenciasPorPiso(int idPiso) {
        var todas = await _repo.GetAll();
        return todas.Where(i => i.Id_piso == idPiso);
    }
}