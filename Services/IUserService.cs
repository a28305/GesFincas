using GesFincas.Models;

namespace GesFincas.Services;

public interface IUserService {
    Task<IEnumerable<User>> ListarTodos();
    Task<User?> ObtenerPorId(int id);
    Task<bool> EliminarUsuario(int id);
}