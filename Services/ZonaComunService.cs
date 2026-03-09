using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class ZonaComunService : IZonaComunService {
    private readonly IZonaComunRepository _repo;
    public ZonaComunService(IZonaComunRepository repo) => _repo = repo;

    public async Task<IEnumerable<ZonaComun>> ListarZonas() => await _repo.GetAll();
    public async Task<IEnumerable<ZonaComun>> ListarPorPiso(int idPiso) => await _repo.GetByPiso(idPiso);
    public async Task<int> CrearZona(ZonaComun zona) => await _repo.Create(zona);
    public async Task<bool> EliminarZona(int id) => await _repo.Delete(id);
}