using GesFincas.Models;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class PisoService : IPisoService {
    private readonly IPisoRepository _repo;
    public PisoService(IPisoRepository repo) => _repo = repo;

    public async Task<IEnumerable<Piso>> ListarTodos() => await _repo.GetAll();
    public async Task<Piso?> ObtenerPorId(int id) => await _repo.GetById(id);
    public async Task<bool> AsignarVecinoAPiso(UserPiso relacion) => await _repo.AddUserToPiso(relacion);
    public async Task<IEnumerable<User>> ObtenerVecinosDePiso(int idPiso) => await _repo.GetUsersByPiso(idPiso);
}