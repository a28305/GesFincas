using GesFincas.Models;

namespace GesFincas.Services;

public interface IPisoService {
    Task<IEnumerable<Piso>> ListarTodos();
    Task<Piso?> ObtenerPorId(int id);
    Task<bool> AsignarVecinoAPiso(UserPiso relacion);
    Task<IEnumerable<User>> ObtenerVecinosDePiso(int idPiso);
}