using GesFincas.Models;
using GesFincas.Models.Dto;
using GesFincas.Repositories;

namespace GesFincas.Services;

public class PisoService : IPisoService {
    private readonly IPisoRepository _repo;
    public PisoService(IPisoRepository repo) => _repo = repo;

    public async Task<IEnumerable<Piso>> ListarTodos() => await _repo.GetAll();
    public async Task<Piso?> ObtenerPorId(int id) => await _repo.GetById(id);
    public async Task<bool> AsignarVecinoAPiso(UserPiso relacion) => await _repo.AddUserToPiso(relacion);
    public async Task<IEnumerable<User>> ObtenerVecinosDePiso(int idPiso) => await _repo.GetUsersByPiso(idPiso);
   
    public async Task<IEnumerable<Piso>> ObtenerPisosDeUsuario(int idUser) {
    // Llama al repositorio para hacer la consulta en la tabla intermedia
    return await _repo.GetPisosByUser(idUser); 
}
    public async Task<bool> CrearPiso(Piso piso) {
        // Aquí podrías añadir lógica adicional (validar que el nombre no esté vacío, etc.)
        return await _repo.CrearPiso(piso);
    }
    public async Task<MiPisoDto?>ObtenerPisoPorUsuario(int userId)
    {
        return await _repo.GetDetallesPisoByUser(userId);
    }
    public async Task<bool> EliminarPiso(int id) => await _repo.Delete(id);
}