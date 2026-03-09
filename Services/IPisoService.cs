using GesFincas.Models;
using GesFincas.Models.Dto;


namespace GesFincas.Services;

public interface IPisoService {
    Task<IEnumerable<Piso>> ListarTodos();
    Task<Piso?> ObtenerPorId(int id);
    Task<bool> AsignarVecinoAPiso(UserPiso relacion);
    Task<IEnumerable<User>> ObtenerVecinosDePiso(int idPiso);
    Task<IEnumerable<Piso>> ObtenerPisosDeUsuario(int idUser);
    Task<bool> CrearPiso(Piso piso);
    Task<MiPisoDto?> ObtenerPisoPorUsuario(int userId);
    Task<bool> EliminarPiso(int id);
}
