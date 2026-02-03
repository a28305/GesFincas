using GesFincas.Models;

namespace GesFincas.Repositories;

public interface IPisoRepository {
    Task<IEnumerable<Piso>> GetAll(); // Para ListarTodos()
    Task<Piso?> GetById(int id);      // Para ObtenerPorId()
    Task<bool> AddUserToPiso(UserPiso relacion); // Para AsignarVecinoAPiso()
    Task<IEnumerable<User>> GetUsersByPiso(int idPiso); // Para ObtenerVecinosDePiso()
}